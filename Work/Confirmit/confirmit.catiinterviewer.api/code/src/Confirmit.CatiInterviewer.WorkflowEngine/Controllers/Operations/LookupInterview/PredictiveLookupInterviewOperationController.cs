using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Exceptions;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.LookupInterview
{
    public class PredictiveLookupInterviewOperationController : BaseOperationController<PredictiveLookupInterviewOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
            public bool ChangingAgentStateInProgress { get; set; }
        }

        public class StartEvent : IEvent { }

        public class CanceledEvent : IEvent { }

        public class CompletedEvent : IEvent
        {
            public LookupInterviewInfo Data;

            public CompletedEvent(LookupInterviewInfo data)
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

        public static OperationStarter<State> Create()
        {
            return new OperationStarter<State>(new StartEvent());
        }

        public PredictiveLookupInterviewOperationController() : base(WorkflowEngine.Common.OperationType.PredictiveLookupInterview)
        {
        }

        public static async Task SendGoReadyRequestToDialer(IDispatcher dispatcher, ConsoleState state)
        {
            try
            {
                await dispatcher.TelephonyService.GoReady(state.Person.CompanyId, state.Telephony.Dialer.DialerId,
                    (long)state.Telephony.CampaignId, state.Person.Id);

                //forcibly raise AgentStateEvent to receive AgentState.Ready because dialer service skip AgentState.READY 
                await dispatcher.RaiseEventAsync(new AgentStateEvent(state.Telephony.Dialer.DialerId,
                    (long)state.Telephony.CampaignId, AgentState.READY));
            }
            catch (TelephonyException e)
            {
                await dispatcher.RaiseEventAsync(new FailedEvent(e.Result));
            }

        }

        public static async Task SendGoNotReadyRequestToDialer(IDispatcher dispatcher, ConsoleState state)
        {

            string breakName = null;
            if (state.Intents.BreakTypeId != null)
            {
                breakName = state.Settings.BreakTypes.First(x => x.Id == state.Intents.BreakTypeId).Name;
            }

            try
            {
                await dispatcher.TelephonyService.GoNotReady(state.Person.CompanyId, state.Telephony.Dialer.DialerId,
                    (long)state.Telephony.CampaignId, state.Person.Id, breakName);
            }
            catch (TelephonyException e)
            {
                await dispatcher.RaiseEventAsync(new FailedEvent(e.Result));
            }
        }

        public static async Task CreateDataForInterviewingOperation(IDispatcher dispatcher, ConsoleState state, CallOutcomeEvent evt)
        {
            if (!state.Telephony.IsAgentAvailableForInterviewing)
            {
                dispatcher.Logger.LogWarning($"Predictive survey recieved call outcome in the wrong state (Agent not ready). Recieved call outcome: {evt.CallOutcome}");
            }

            var projectId = dispatcher.SurveyService.CampaignIdToProjectId(evt.CampaignId);
            var callId = (int)evt.CallId;

            var (isLock, call) = await dispatcher.InterviewService.GetCallWithTryLock(state.Person.CompanyId, callId, CallLockMode.TryLockAny, CallMode.Live);

            if (call == null || !isLock)
            {
                await dispatcher.RaiseEventAsync(new FailedEvent(DialerErrorCode.UnknownError));
                return;
            }

            var lookup = await dispatcher.InterviewService.GetLookupInterview(state.Person.CompanyId, call, CallOutcome.Connected);

            if (lookup.ActiveDial == null)
            {
                lookup.ActiveDial = await dispatcher.ActiveDialService.CreateOutboundCall(state.Person.CompanyId,
                    state.Telephony.Dialer.DialerId, projectId, evt.CampaignId, callId);
            }

            await dispatcher.ActiveDialService.OnDialNotifyOutcome(state.Person.CompanyId, state.Person.Id, lookup.ActiveDial, new CallOutcomeData() {
                DialerCallOutcome = evt.CallOutcome,
                DialerCallerId = evt.DialerCallerId,
                RingTime = evt.RingTime,
                CallOutcomeMetadata = evt.CallOutcomeMetadata
            });

            await dispatcher.RaiseEventAsync(new CompletedEvent(lookup));
        }

        public static async Task ProcessPreviewInPredictiveCall(IDispatcher dispatcher, ConsoleState state, ScreenPopEvent evt)
        {
            if (!state.Telephony.IsAgentAvailableForInterviewing)
            {
                dispatcher.Logger.LogWarning($"Predictive survey recieved ScreenPop in the wrong state (Agent not ready).");
            }

            var callId = (int)evt.CallId;

            var (isLock, call) = await dispatcher.InterviewService.GetCallWithTryLock(state.Person.CompanyId,
                    callId, CallLockMode.TryLockAny, CallMode.Live);

            if (call == null || !isLock)
            {
                await dispatcher.ActiveDialService.CompleteCall(state.Person.CompanyId, state.Person.Id,
                    state.Telephony, evt.DialerId, evt.CampaignId, state.Person.Id, 0, callId, true, null,
                    InterviewStatus.FromCallOutcome(CallOutcome.InterruptedBySystem), CallCompleteStatus.DropBySystem);
                return;
            }

            var lookup = await dispatcher.InterviewService.GetLookupInterview(state.Person.CompanyId, call, CallOutcome.NotDefined);

            await dispatcher.RaiseEventAsync(new CompletedEvent(lookup));
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent _:
                    if (state.Telephony.LastDialerCallOutcomeEvent != null)
                    {
                        scheduler.Schedule("CreateDataForInterviewingOperation", CreateDataForInterviewingOperation, state, state.Telephony.LastDialerCallOutcomeEvent);
                        state.Telephony.LastDialerCallOutcomeEvent = null;
                        break;
                    }
                    if (state.Telephony.LastDialerScreenPopEvent != null)
                    {
                        scheduler.Schedule("ProcessPreviewInPredictiveCall", ProcessPreviewInPredictiveCall, state, state.Telephony.LastDialerScreenPopEvent);
                        state.Telephony.LastDialerScreenPopEvent = null;
                        break;
                    }
                    if (!state.Telephony.IsAgentAvailableForInterviewing)
                    {
                        scheduler.Schedule("SendGoReadyRequestToDialer", SendGoReadyRequestToDialer, state);
                        operation.ChangingAgentStateInProgress = true;
                    }
                    break;
                case AgentStateEvent e:
                    switch (e.AgentState)
                    {
                        case AgentState.NOTREADY:
                            operation.ChangingAgentStateInProgress = false;
                            scheduler.Schedule(new CanceledEvent());
                            break;

                        case AgentState.READY:
                            if (state.Intents.HasActive())
                            {
                                scheduler.Schedule("SendGoNotReadyRequestToDialer", SendGoNotReadyRequestToDialer, state);
                                operation.ChangingAgentStateInProgress = true;
                                break;
                            }

                            operation.ChangingAgentStateInProgress = false;
                            break;
                    }
                    break;

                case IOperationCancelingIntentEvent e when e.Active && !operation.ChangingAgentStateInProgress:
                    if (state.Telephony.IsAgentAvailableForInterviewing)
                    {
                        scheduler.Schedule("SendGoNotReadyRequestToDialer", SendGoNotReadyRequestToDialer, state);
                        operation.ChangingAgentStateInProgress = true;
                    }
                    else
                    {
                        scheduler.Schedule(new CanceledEvent());
                    }
                    break;

                case CallOutcomeEvent e:
                    scheduler.Schedule("CreateDataForInterviewingOperation", CreateDataForInterviewingOperation, state, e);
                    state.Telephony.LastDialerCallOutcomeEvent = null;
                    break;

                case ScreenPopEvent e:
                    scheduler.Schedule("ProcessPreviewInPredictiveCall", ProcessPreviewInPredictiveCall, state, e);
                    state.Telephony.LastDialerScreenPopEvent = null;
                    break;
            }
        }
    }
}
