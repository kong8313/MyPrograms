using System;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Extensions;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers
{
    public class ConsoleHistoryController : IConsoleStateController
    {
        public void Reduce(ConsoleState state, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                //case LoginEvent _: break;
                //LoginEventHistory is adding in LoginOperationController.Start
                //case LogoutEvent _: break;
                //LogoutEventHistory is adding in LogoutOperationController.Start
                case CompleteInterviewOperationController.CompletedEvent e when e.Data.OperationType != CompleteInterviewOperationType.NotConnectedCall:
                    if (!state.Times.LastInterviewCompleteTime.HasValue)
                        throw new ArgumentNullException($"Argument is null: {nameof(state.Times.LastInterviewCompleteTime)}");

                    var interviewCompleteTime = state.Times.LastInterviewCompleteTime.Value;
                    var waitingDurationSeconds = state.Times.LastWaitingTime.GetIntTotalSeconds();
                    
                    TimeSpan displayTimeSpan;
                    if (e.Data.Survey.DialingMode == DialingMode.Automatic)
                        displayTimeSpan = (state.Times.InterviewDisplayedTime - state.Times.FirstCallConnectedTime) ?? TimeSpan.Zero;
                    else
                        displayTimeSpan = (state.Times.InterviewDisplayedTime - state.Times.InterviewDeliveryStartedTime) ?? TimeSpan.Zero;
                    var displayTime = (int)Math.Round(displayTimeSpan.TotalMilliseconds);
                    
                    var interviewDurationSeconds = state.Times.LastInterviewingTime.GetIntTotalSeconds();
                    var openEndReviewDurationSeconds = state.Times.LastOpenendReviewDuration.GetIntTotalSeconds();
                    var dialHistories = state.Telephony.DialHistories.ToArray();
                    
                    //remove additional calculations and just use state.Times.LastPreviewTime, state.Times.LastConnectedTime, state.Times.LastWrapTime when CATI-5497 is released
                    var previewTimeInSeconds = 0;
                    if (DialingModeService.GetDialingMode(e.Data.Survey, e.Data.Interview, e.Data.Call.DialType) == DialingMode.Preview)
                        previewTimeInSeconds = state.Times.LastPreviewTime != TimeSpan.Zero ? state.Times.LastPreviewTime.GetIntTotalSeconds() : ((state.Times.FirstCallConnectedTime ?? state.Times.LastCallConnectionAttempt) - state.Times.LastInterviewDeliveryTime)?.GetIntTotalSeconds() ?? 0;
                    var connectedTimeSeconds = state.Times.LastConnectedTime != TimeSpan.Zero ? state.Times.LastConnectedTime.GetIntTotalSeconds() : ((state.Times.LastCallDisconnectedTime ?? state.Times.LastInterviewCompleteTime) - state.Times.FirstCallConnectedTime)?.GetIntTotalSeconds() ?? 0;
                    var wrapTimeSeconds = state.Times.LastWrapTime != TimeSpan.Zero ? state.Times.LastWrapTime.GetIntTotalSeconds() : ((state.Times.LastOpenendReviewStartTime ?? state.Times.LastInterviewCompleteTime) - (state.Times.LastCallDisconnectedTime ?? state.Times.LastCallConnectionAttempt))?.GetIntTotalSeconds() ?? 0;
                    
                    state.Telephony.DialHistories.Clear();
                    state.Times.LastOpenendReviewStartTime = null;
                    state.Times.FirstCallConnectedTime = null;
                    state.Times.LastCallDisconnectedTime = null;
                    state.Times.LastCallConnectionAttempt = null;
                    state.Times.InterviewDisplayedTime = null;
                    state.Times.InterviewDeliveryStartedTime = null;

                    scheduler.Schedule("CompleteInterviewEventHistory",
                        async dispatcher =>
                        {
                            await dispatcher.HistoryService.AddCompleteInterviewRecord(
                                state.Person,
                                interviewCompleteTime,
                                waitingDurationSeconds,
                                displayTime,
                                interviewDurationSeconds,
                                openEndReviewDurationSeconds,
                                previewTimeInSeconds,
                                connectedTimeSeconds,
                                wrapTimeSeconds,
                                e.Data.Interview,
                                e.Data.Survey.ProjectId,
                                e.Data.Its,
                                e.Data.Appointment?.Id,
                                e.Data.LinkedInterviewSessionId,
                                e.Data.CallAttemptNumber,
                                dialHistories,
				                state.Person.DialType,
                                state.SessionId);
                            dispatcher.MetricsService.InterviewFinished(state.Person.CompanyId, state.Person.CompanyName, interviewDurationSeconds, displayTime, waitingDurationSeconds);
                        });
                    break;
                case CompleteInterviewOperationController.CompletedEvent e when e.Data.OperationType == CompleteInterviewOperationType.NotConnectedCall:
                    var dialHistories2 = state.Telephony.DialHistories.ToArray();
                    state.Telephony.DialHistories.Clear();
                    scheduler.Schedule("CompleteInterviewEventHistory",
                        dispatcher => dispatcher.HistoryService.AddCompleteInterviewRecord(
                            state.Person,
                            scheduler.GetUtcNow(),
                            0,
                            0,
                            0,
                            0,
                            0,
                            0,
                            0,
                            e.Data.Interview,
                            e.Data.Survey.ProjectId,
                            e.Data.Its,
                            e.Data.Appointment?.Id,
                            e.Data.LinkedInterviewSessionId,
                            e.Data.CallAttemptNumber,
                            dialHistories2,
			                state.Person.DialType,
                            state.SessionId));
                    break;
                case BreakOperationController.StartEvent e:
                    scheduler.Schedule("BreakStartedEventHistory",
                        dispatcher =>
                            dispatcher.HistoryService.AddBreakStartedRecord(state.Person, e.SurveyId ?? 0, e.BreakTypeId, state.SessionId));
                    break;
                case BreakOperationController.CompletedEvent _:
                    scheduler.Schedule("BreakFinishedEventHistory",
                        dispatcher => dispatcher.HistoryService.AddBreakFinishedRecord(state.Person));
                    break;
            }
        }
    }
}
