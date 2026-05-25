using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Exceptions;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing
{
    public class CompleteInterviewOperationController : BaseOperationController<CompleteInterviewOperationController.State>
    {
        public CompleteInterviewOperationController() : base(WorkflowEngine.Common.OperationType.CompleteInterview)
        {
        }

        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
        }

        public class StartEvent : IEvent
        {
            public CompleteInterviewData CompleteData { get; set; }

            public StartEvent(CompleteInterviewData completeData)
            {
                CompleteData = completeData;
            }
        }

        public class CompletedEvent : IEvent
        {
            public CompleteInterviewData Data { get; set; }

            internal CompletedEvent(CompleteInterviewData data)
            {
                Data = data;
            }
        }

        public class FailedEvent : ITelephonyErrorEvent
        {
            public DialerErrorCode TelephonyError { get; set; }

            public FailedEvent(DialerErrorCode telephonyError)
            {
                TelephonyError = telephonyError;
            }
        }

        private static async Task CompleteInterview(IDispatcher dispatcher, ConsoleState state,
            CompleteInterviewData data)
        {
            var extendedStatusInfo = await GetStatusInfo(dispatcher, state, data);

            if (data.RecordingId != 0)
            {
                await dispatcher.RecordingService.UpdateRecordingRecord(state.Person.CompanyId, data.RecordingId,
                data.Its);
            }

            if (data.OperationType != CompleteInterviewOperationType.TransferComplete &&
                data.OperationType != CompleteInterviewOperationType.TransferCancel)
            {
                data.LinkedInterviewSessionId = await DetectLinkedInterviewSessionId(dispatcher, state);



                var completeParams = new CompleteInterviewParameters {
                    OperationType = data.OperationType,
                    ITS = data.Its,
                    CallCenterId = state.Person.CallCenterId,
                    CallDeliveryTime = data.InterviewStartTime,
                    LastCallPersonId = state.Person.Id,
                    WaitingTime = state.Times.LastWaitingTime,
                    ConnectedTime = state.Times.LastConnectedTime,
                    WrapTime = state.Times.LastWrapTime,
                    PreviewTime = state.Times.LastPreviewTime,
                    OpenEndReviewingTime = state.Times.LastOpenendReviewDuration,
                    InterviewingTime = state.Times.LastInterviewingTime,
                    LinkedInterviewSessionId = data.LinkedInterviewSessionId,
                    DialHistories = GetDialHistory(dispatcher, state)
                };

                int callAttemptNumber;
                if (data.OperationType == CompleteInterviewOperationType.NotConnectedCall)
                    callAttemptNumber = await dispatcher.InterviewService.IncrementCallAttemptCount(data.Survey, data.Interview);
                else
                    callAttemptNumber = await dispatcher.InterviewService.GetCallAttemptCount(data.Survey.ProjectId, data.Interview.InterviewId);
                
                data.CallAttemptNumber = callAttemptNumber;
                completeParams.CallAttemptNumber = callAttemptNumber;
                
                await dispatcher.InterviewService.CompleteInterviewAsync(state.Person.CompanyId, data.Survey, data.Interview, completeParams);
            }

            if (state.Task.LinkedCallId == null || data.OperationType == CompleteInterviewOperationType.TransferComplete)
            {
                await CompleteInterviewInDialer(dispatcher, state, data, extendedStatusInfo, !state.Intents.HasActive());
            }

            await dispatcher.RaiseEventAsync(new CompletedEvent(data));
        }

        public static OperationStarter<State> Create(CompleteInterviewData completeInterviewData)
        {
            return new OperationStarter<State>(new StartEvent(completeInterviewData));
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    scheduler.Schedule("CompleteInterview", CompleteInterview, state, e.CompleteData);
                    state.Telephony.LastDialerCallOutcomeEvent = null;
                    state.Telephony.LastDialerScreenPopEvent = null;
                    break;
            }
        }

        private static List<DialHistory> GetDialHistory(IDispatcher dispatcher, ConsoleState state)
        {
            var history = state.Telephony.DialHistories.ToList();

            if (state.Telephony.ActiveDial != null)
            {
                history.Add(new DialHistory {
                    DialId = state.Telephony.ActiveDial.Id,
                    StartTime = state.Telephony.ActiveDial.ActiveDialStart,
                    FinishTime = dispatcher.TimeService.GetUtcNow(),
                    DialerCallerId = state.Telephony.ActiveDial.DialerCallerId,
                    TelephoneNumber = state.Telephony.ActiveDial.TelephoneNumber,
                    RingTime = state.Telephony.ActiveDial.RingTime,
                    CallOutcomeMetadata = state.Telephony.ActiveDial.CallOutcomeMetadata,
                    DialerCallOutcome =  state.Telephony.ActiveDial.DialerCallOutcome
                });
            }

            return history;
        }

        private static async Task CompleteInterviewInDialer(IDispatcher dispatcher, ConsoleState state,
            CompleteInterviewData data, ExtendedStatusInfo extendedStatusInfo, bool makeAgentReady)
        {
            if (state.Telephony.Dialer != null)
            {
                using (new ExecutionTimeLogger())
                {
                    var interviewStatus = InterviewStatus.FromExtendedStatusInfo(extendedStatusInfo);

                    string breakName = null;

                    if (!makeAgentReady && state.Intents.BreakTypeId != null)
                    {
                        breakName = state.Settings.BreakTypes.FirstOrDefault(x => x.Id == state.Intents.BreakTypeId)
                            ?.Name;
                    }

                    try
                    {
                        await dispatcher.ActiveDialService.CompleteCall(state.Person.CompanyId, state.Person.Id,
                            state.Telephony, state.Telephony.Dialer.DialerId, data.Survey.CampaignId,
                            state.Person.Id, data.Interview?.InterviewId ?? 0, data.Call?.Id ?? 0, makeAgentReady,
                            breakName, interviewStatus, CallCompleteStatus.CompleteByScript);

                        await dispatcher.RaiseEventAsync(new AgentStateEvent(state.Telephony.Dialer.DialerId,
                            data.Survey.CampaignId, makeAgentReady ? AgentState.READY : AgentState.NOTREADY));
                    }
                    catch (TelephonyException e)
                    {
                        await dispatcher.RaiseEventAsync(new FailedEvent(e.Result));
                        return;
                    }
                }
            }
        }

        private static async Task<int?> DetectLinkedInterviewSessionId(IDispatcher dispatcher, ConsoleState state)
        {
            if (state.Task.LinkedCallId != null && state.Task.LinkedInterviewSessionId == null)
            {
                return await dispatcher.InterviewService.GetNextLinkedInterviewSessionId(state.Person.CompanyId);
            }

            return state.Task.LinkedInterviewSessionId;

        }

        private static async Task<ExtendedStatusInfo> GetStatusInfo(IDispatcher dispatcher, ConsoleState state, CompleteInterviewData data)
        {
            // replace 'NotDefined' status with the status from survey database. Used when for some reason
            // status was not supplied by survey engine on the "OK" page.
            if (data.Its == (int)CallOutcome.NotDefined)
            {
                var itsFromSurvey = await dispatcher.InterviewService.GetItsFromSurvey(data.Survey.ProjectId, data.Interview.InterviewId);
                if (itsFromSurvey != null)
                {
                    data.Its = itsFromSurvey.Value;
                }
            }
            
            var extendedStatus = await dispatcher.SurveyService.GetExtendedStatusAsync(state.Person.CompanyId, data.Survey.StateGroupId, data.Its);

            // replace not existed its with ExtendedStatus Error
            if (extendedStatus == null)
            {
                extendedStatus = await dispatcher.SurveyService.GetExtendedStatusAsync(state.Person.CompanyId, data.Survey.StateGroupId, (int)CallOutcome.Error);
            };

            data.Its = extendedStatus.StateId;
            return extendedStatus;
        }
    }
}
