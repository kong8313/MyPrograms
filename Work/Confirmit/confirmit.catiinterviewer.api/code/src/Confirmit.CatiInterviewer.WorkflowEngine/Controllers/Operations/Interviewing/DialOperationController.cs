using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Exceptions;
using Confirmit.CatiInterviewer.WorkflowEngine.Extensions;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing
{
    public class DialOperationController : BaseOperationController<DialOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState, IStateWithSurveyInfo, IStateWithInterviewInfo
        {
            public DialInfo DialInfo { get; set; }
            public bool IsPendingState { get; set; }
            public CallOutcome LastCallOutcome { get; set; } = CallOutcome.NotDefined;
            public string LastDialerCallerId { get; set; }
            public int LastRingTime { get; set; }
            public Dictionary<string, string> LastCallOutcomeMetadata { get; set; }
            SurveyInfo IStateWithSurveyInfo.Survey => DialInfo?.Survey;
            InterviewInfo IStateWithInterviewInfo.Interview=> DialInfo?.Interview;
        }

        public class StartEvent : IEvent
        {
            public DialInfo DialInfo { get; }

            public StartEvent(DialInfo dialInfo)
            {
                DialInfo = dialInfo;
            }
        }

        public class FailedEvent : ITelephonyErrorEvent
        {
            public DialerErrorCode TelephonyError { get; set; }

            public FailedEvent() { }
            public FailedEvent(DialerErrorCode telephonyError)
            {
                TelephonyError = telephonyError;
            }
        }

        public class HangupCompletedEvent : IEvent { }

        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class CompletedEvent : ISerializableOperationResultEvent
        {
            public CallOutcome CallOutcome { get; set; }
            public string PhoneNumber { get; set; }

            public CompletedEvent() { }
            public CompletedEvent(CallOutcome callOutcome, string phoneNumber)
            {
                CallOutcome = callOutcome;
                PhoneNumber = phoneNumber;
            }
        }

        public DialOperationController() : base(WorkflowEngine.Common.OperationType.Dialing) { }

        public static OperationStarter<State> Create(DialInfo dialInfo)
        {
            return new OperationStarter<State>(new StartEvent(dialInfo));
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    operation.DialInfo = e.DialInfo;
                    scheduler.Schedule("Dial", Dial, state, operation.DialInfo);
                    break;
                case CallOutcomeEvent e when e.IsCurrentCall(state, operation.DialInfo):
                    if (!operation.IsPendingState)
                    {
                        operation.IsPendingState = true;
                        scheduler.Schedule("ProcessDialOutcome", ProcessDialOutcome, state, operation.DialInfo, new CallOutcomeData() {
                            DialerCallOutcome = e.CallOutcome,
                            DialerCallerId = e.DialerCallerId,
                            RingTime = e.RingTime,
                            CallOutcomeMetadata = e.CallOutcomeMetadata
                        });
                    }
                    else
                    {
                        operation.LastCallOutcome = e.CallOutcome;
                        operation.LastDialerCallerId = e.DialerCallerId;
                        operation.LastRingTime = e.RingTime;
                        operation.LastCallOutcomeMetadata = e.CallOutcomeMetadata;
                    }
                    break;
                case HangupEvent _:
                    if (!operation.IsPendingState)
                    {
                        operation.IsPendingState = true;
                        scheduler.Schedule("Hangup", dispatcher => Hangup(state, operation, dispatcher));
                    }
                    break;
                case HangupCompletedEvent _:
                    if (operation.LastCallOutcome != CallOutcome.NotDefined)
                    {
                        scheduler.Schedule("ProcessDialOutcome", ProcessDialOutcome, state, operation.DialInfo, new CallOutcomeData() {
                            DialerCallOutcome = operation.LastCallOutcome,
                            DialerCallerId = operation.LastDialerCallerId,
                            RingTime = operation.LastRingTime,
                            CallOutcomeMetadata = operation.LastCallOutcomeMetadata
                        });
                    }
                    else
                    {
                        operation.IsPendingState = false;
                    }
                    break;
            }
        }

        private static async Task Dial(IDispatcher dispatcher, ConsoleState state, DialInfo info)
        {
            try
            {
                var isBlackListEnabledAndTelephoneNumberInBlacklist =
                    await dispatcher.InterviewService.IsBlackListEnabledAndTelephoneNumberInBlacklist(state.Person.CompanyId,
                        info.Survey.Id, info.Interview.InterviewId, info.PhoneNumber);
                if (isBlackListEnabledAndTelephoneNumberInBlacklist)
                {
                    await dispatcher.RaiseEventAsync(new CompletedEvent() { CallOutcome = CallOutcome.Blacklist, PhoneNumber = info.PhoneNumber });
                    return;
                }

                var activeDial = await dispatcher.ActiveDialService.GetByCallId(state.Person.CompanyId, info.Call.Id);
                await dispatcher.ActiveDialService.Dial(state.Person.CompanyId, state.Person.Id, activeDial,
                    state.Telephony.Dialer, info.Survey, info.Interview, info.Call, info.PhoneNumber);
            }
            catch (TelephonyException e)
            {
                await dispatcher.RaiseEventAsync(new FailedEvent(e.Result));
            }
        }

        private static async Task ProcessDialOutcome(IDispatcher dispatcher, ConsoleState state, DialInfo info, CallOutcomeData callOutcome)
        {
            var dial = await dispatcher.ActiveDialService.GetByCallId(state.Person.CompanyId, info.Call.Id);

            if (dial == null && callOutcome.DialerCallOutcome == CallOutcome.Connected)
            {
                dial = await dispatcher.ActiveDialService.CreateOutboundCall(state.Person.CompanyId, state.Telephony.Dialer.DialerId, info.Survey.ProjectId, info.Survey.CampaignId, info.Call.Id);
            }

            await dispatcher.ActiveDialService.OnDialNotifyOutcome(state.Person.CompanyId, state.Person.Id, dial, callOutcome);

            await dispatcher.RaiseEventAsync(new CompletedEvent(callOutcome.DialerCallOutcome, info.PhoneNumber));
        }

        private static async Task Hangup(ConsoleState state, State operation, IDispatcher dispatcher)
        {
            try
            {
                await dispatcher.ActiveDialService.Hangup(
                    state.Person.CompanyId, state.Person.Id, operation.DialInfo.Survey.CampaignId, 
                    operation.DialInfo.Interview?.InterviewId ?? 0, operation.DialInfo.Call?.Id ?? 0, state.Telephony);
                await dispatcher.RaiseEventAsync(new HangupCompletedEvent());
            }
            catch (TelephonyException e)
            {
                await dispatcher.RaiseEventAsync(new FailedEvent(e.Result));
            }
        }
    }
}