using System;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.ConfigureTaskChoice;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.LookupInterview;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers
{
    class ConsoleTimesController : IConsoleStateController
    {
        public void Reduce(ConsoleState state, IEvent evt, IScheduler scheduler)
        {
            var utcNow = scheduler.GetUtcNow();
            switch (evt)
            {
                case LoginEvent _ when state.Times.StartSessionTime == DateTime.MinValue:
                    state.Times.StartSessionTime = utcNow;
                    break;
                case LogoutEvent _:
                    state.Times.EndSessionTime = utcNow;
                    break;
                case InterviewingWorkflowController.StartEvent _:
                    state.Times.LastInterviewDeliveryTime = utcNow;
                    state.Times.LastWaitingTime = utcNow - state.Times.LastWaitingStartTime;
                    break;
                case OpenendReviewEvent _:
                    state.Times.LastOpenendReviewStartTime = utcNow;
                    break;
                case CompleteInterviewEvent _:
                    state.Times.LastInterviewCompleteTime = utcNow;
                    state.Times.LastInterviewingTime = (utcNow - state.Times.LastInterviewDeliveryTime) ?? TimeSpan.Zero;
                    state.Times.LastOpenendReviewDuration = (utcNow - state.Times.LastOpenendReviewStartTime) ?? TimeSpan.Zero;
                    state.Times.LastPreviewTime = (state.Times.FirstCallConnectedTime ?? state.Times.LastCallConnectionAttempt) - state.Times.LastInterviewDeliveryTime ?? TimeSpan.Zero;
                    state.Times.LastConnectedTime = (state.Times.LastCallDisconnectedTime ?? state.Times.LastInterviewCompleteTime) - state.Times.FirstCallConnectedTime ?? TimeSpan.Zero;
                    state.Times.LastWrapTime = ((state.Times.LastOpenendReviewStartTime ?? state.Times.LastInterviewCompleteTime) - (state.Times.LastCallDisconnectedTime ?? state.Times.LastCallConnectionAttempt)) ?? TimeSpan.Zero;
                    break;
                case BreakOperationController.StartEvent _:
                    state.Times.LastBreakStartTime = utcNow;
                    break;
                case BreakOperationController.CompletedEvent _:
                    state.Times.LastBreakCompleteTime = utcNow;
                    state.Times.LastBreakDuration = (utcNow - state.Times.LastBreakStartTime) ?? TimeSpan.Zero;
                    break;
                case InterviewLookupOperationController.CompletedEvent _:
                case PredictiveLookupInterviewOperationController.CompletedEvent _:
                case IncomingTransferOperationController.CompletedEvent _:
                    state.Times.InterviewDeliveryStartedTime = utcNow;
                    break;
                case CommitInterviewStartEvent _:
                    state.Times.InterviewDisplayedTime = utcNow;
                    break;
                case InterviewingOperationController.TelephoneConnectionStateChangedEvent e:
                    if (e.CallConnectionState == DialConnectionState.Connected)
                    {
                        state.Times.FirstCallConnectedTime ??= utcNow;
                        state.Times.LastCallDisconnectedTime = null;
                        state.Times.LastCallConnectionAttempt = null;
                    }

                    if (e.CallConnectionState == DialConnectionState.Disconnected && e.PreviousCallConnectionState == DialConnectionState.Connected)
                        state.Times.LastCallDisconnectedTime = utcNow;

                    if (e.CallConnectionState == DialConnectionState.Disconnected)
                        state.Times.LastCallConnectionAttempt = utcNow;

                    break;
            }
        }
    }
}