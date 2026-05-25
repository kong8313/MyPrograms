using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Exceptions;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing
{
    public class OutgoingTransferOperationController : BaseOperationController<OutgoingTransferOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
            public SurveyInfo Survey { get; set; }
            public CallInfo Call { get; set; }
            public CallInfo InitialCallInfo { get; set; }
            public InterviewInfo Interview { get; set; }
            public TransferOptions Options { get; set; }
            public string TransferId { get; set; }
            public bool Initialized { get; set; }
            public bool IsCancelRequested { get; set; }
            public ConnectionState ConnectionState { get; set; }
            public TransferParticipant Initiator { get; set; }
            public TransferParticipant Respondent { get; set; }
            public TransferParticipant Target { get; set; }
            public bool IsResourceHidden { get; set; }
            public string ResourceDescription { get; set; }
            public bool TransferCancelStarted { get; set; }
        }

        public class StartEvent : IActivityLoggableEvent
        {
            public SurveyInfo Survey { get; set; }
            public CallInfo Call { get; set; }
            public InterviewInfo Interview { get; set; }
            public TransferOptions Options { get; set; }

            public StartEvent(SurveyInfo survey, CallInfo call, InterviewInfo interview, TransferOptions options)
            {
                Survey = survey;
                Call = call;
                Interview = interview;
                Options = options;
            }

            public int ActivityEventTypeId => ActivityEventType.TransferStarted;
            public string ActivityEventName => ActivityEventNames.TransferStarted;

            public Dictionary<string, string> GetActivityDetails()
            {
                var details = new Dictionary<string, string>();
                if (Options != null)
                {
                    details["TransferType"] = Options.Type.ToString();
                    if (!string.IsNullOrEmpty(Options.Resource))
                    {
                        details["TargetResource"] = Options.Resource;
                    }
                }
                return details;
            }
        }

        public class InitializedEvent : IEvent
        {
            public InitializedEvent(string trasnferId)
            {
                TrasnferId = trasnferId;
            }

            public string TrasnferId { get; set; }
        }

        public class UpdateResourceEvent : IEvent
        {
            public UpdateResourceEvent(bool isResourceHidden, string resourceDescription)
            {
                IsResourceHidden = isResourceHidden;
                ResourceDescription = resourceDescription;
            }

            public bool IsResourceHidden { get; set; }
            public string ResourceDescription { get; set; }
        }

        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class FailedEvent : IUserMessageEvent, ISerializableOperationResultEvent
        {
            public TransferOptions Options { get; set; }
            public Message Message { get; set; }

            public FailedEvent() { }
            public FailedEvent(TransferOptions options, Message message)
            {
                Options = options;
                Message = message;
            }

            public string Description => $"OutgoingTransferFailed[{Message?.MessageCode}]";
        }

        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class CompletedEvent : ISerializableOperationResultEvent, IActivityLoggableEvent
        {
            public CompletedEvent() { }
            public CompletedEvent(TransferOptions options, string transferId)
            {
                Options = options;
                TransferId = transferId;
            }

            public TransferOptions Options { get; set; }
            public string TransferId { get; }

            public int ActivityEventTypeId => ActivityEventType.TransferCompleted;
            public string ActivityEventName => ActivityEventNames.TransferCompleted;

            public Dictionary<string, string> GetActivityDetails()
            {
                var details = new Dictionary<string, string>();
                if (!string.IsNullOrEmpty(TransferId))
                {
                    details["TransferId"] = TransferId;
                }
                if (Options != null)
                {
                    details["TransferType"] = Options.Type.ToString();
                }
                return details;
            }
        }

        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class CanceledEvent : ISerializableOperationResultEvent, IActivityLoggableEvent
        {
            public CanceledEvent() { }
            public CanceledEvent(TransferOptions options, string transferId)
            {
                Options = options;
                TransferId = transferId;
            }

            public TransferOptions Options { get; set; }
            public string TransferId { get; }

            public int ActivityEventTypeId => ActivityEventType.TransferCanceled;
            public string ActivityEventName => ActivityEventNames.TransferCanceled;

            public Dictionary<string, string> GetActivityDetails()
            {
                var details = new Dictionary<string, string>();
                if (!string.IsNullOrEmpty(TransferId))
                {
                    details["TransferId"] = TransferId;
                }
                if (Options != null)
                {
                    details["TransferType"] = Options.Type.ToString();
                }
                return details;
            }
        }

        public class AutoCompleteColdTransferEvent : IEvent
        {

        }

        public OutgoingTransferOperationController() : base(WorkflowEngine.Common.OperationType.OutgoingTransfer) { }

        public static OperationStarter<State> Create(SurveyInfo survey, CallInfo call, InterviewInfo interview, TransferOptions options)
        {
            return new OperationStarter<State>(new StartEvent(survey, call, interview, options));
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    operation.Survey = e.Survey;
                    operation.Call = e.Call;
                    operation.Interview = e.Interview;
                    operation.Options = e.Options;
                    operation.ConnectionState = ConnectionState.InitiatorToTarget;
                    operation.InitialCallInfo = new CallInfo();
                    operation.TransferCancelStarted = false;
                    CopyCallInfo(operation.Call, operation.InitialCallInfo);
                    scheduler.Schedule("StartTransfer", StartTransfer, state.CallCenter, state.Person, e.Survey, e.Call, e.Interview, e.Options);
                    break;
                case AutoCompleteColdTransferEvent e:
                    CopyCallInfo(operation.InitialCallInfo, operation.Call);
                    scheduler.Schedule("CompleteTransfer", CompleteTransfer, state.CallCenter, state.Person, operation.Call, operation.Options);
                    break;
                case InitializedEvent e:
                    operation.TransferId = e.TrasnferId;
                    operation.Initialized = true;
                    if (operation.IsCancelRequested)
                    {
                        CopyCallInfo(operation.InitialCallInfo, operation.Call);
                        scheduler.Schedule("CancelTransfer", CancelTransfer, state.CallCenter, state.Person, operation.Call, operation.Options);
                    }
                    break;
                case TransferConfigureEvent e:
                    if (operation.Initialized)
                    {
                        operation.ConnectionState = e.ConnectionState;
                        scheduler.Schedule("ConfigureTransfer", ConfigureTransfer, state.Person, operation.Call, e.ConnectionState);
                    }
                    else
                        operation.IsCancelRequested = true;
                    break;
                case TransferCancelEvent e:
                    if (operation.Initialized && !operation.TransferCancelStarted)
                    {
                        operation.TransferCancelStarted = true;
                        CopyCallInfo(operation.InitialCallInfo, operation.Call);
                        scheduler.Schedule("CancelTransfer", CancelTransfer, state.CallCenter, state.Person, operation.Call, operation.Options);
                    }
                    else
                        operation.IsCancelRequested = true;
                    break;
                case HangupEvent e:
                    if (operation.Initialized)
                    {
                        CopyCallInfo(operation.InitialCallInfo, operation.Call);
                        scheduler.Schedule("CancelTransfer", CancelTransfer, state.CallCenter, state.Person, operation.Call, operation.Options);
                    }
                    else
                        operation.IsCancelRequested = true;
                    break;
                case TransferCompleteEvent e:
                    if (operation.Initialized)
                    {
                        CopyCallInfo(operation.InitialCallInfo, operation.Call);
                        scheduler.Schedule("CompleteTransfer", CompleteTransfer, state.CallCenter, state.Person, operation.Call, operation.Options);
                    }
                    else
                        scheduler.Schedule(MessageFactory.CreateUnexpectedEventError(e));
                    break;
                case TransferStateEvent e:
                    // Skip stale TransferState events that would revert Target from Agent back to AgentGroup.
                    // This can happen when multiple TransferState notifications from the dialer are processed
                    // out of order across different pods (race condition with load balancer routing).
                    if (operation.Target?.ParticipantType == ParticipantType.Agent &&
                        e.Target?.ParticipantType == ParticipantType.AgentGroup)
                    {
                        break;
                    }
                    operation.ConnectionState = e.ConnectionState ?? operation.ConnectionState;
                    operation.Initiator = e.Initiator;
                    operation.Target = e.Target;
                    operation.Respondent = e.Respondent;
                    if (state.Person.AgentType == AgentType.IvrAgent &&
                        operation.ConnectionState == ConnectionState.InitiatorToTarget &&
                        operation.Target.DialingState == DialingState.Connected)
                    {
                        CopyCallInfo(operation.InitialCallInfo, operation.Call);
                        scheduler.Schedule("CompleteTransfer", CompleteTransfer, state.CallCenter, state.Person, operation.Call, operation.Options);
                    }
                    break;
                case UpdateResourceEvent e:
                    operation.IsResourceHidden = e.IsResourceHidden;
                    operation.ResourceDescription = e.ResourceDescription;
                    break;
            }
        }

        private void CopyCallInfo(CallInfo source, CallInfo destination)
        {
            destination.ResourceType = source.ResourceType;
            destination.Resource = source.Resource;
            destination.CallState = source.CallState;
            destination.Priority = source.Priority;
            destination.ShiftId = source.ShiftId;
            destination.TimeInShift = source.TimeInShift;
        }

        private static async Task StartTransfer(IDispatcher dispatcher, CallCenterInfo callCenter, PersonInfo person, SurveyInfo survey, CallInfo call, InterviewInfo interview, TransferOptions options)
        {
            try
            {
                switch (options.Type)
                {
                    case TransferType.InternalCold:
                        {
                            var transferId = await InitializeInternalTransfer(dispatcher, callCenter, person, survey, call, interview, options);
                            if (transferId != null)
                            {
                                await dispatcher.RaiseEventAsync(new AutoCompleteColdTransferEvent());
                            }
                        }
                        break;
                    case TransferType.InternalWarm:
                        {
                            var transferId = await InitializeInternalTransfer(dispatcher, callCenter, person, survey, call, interview, options);
                            if (transferId != null)
                            {
                                await dispatcher.RaiseEventAsync(new InitializedEvent(transferId));
                            }
                        }
                        break;
                    case TransferType.ExternalCold:
                        {
                            await InitializeExternalTransfer(dispatcher, person, call, interview, options);
                            await dispatcher.RaiseEventAsync(new AutoCompleteColdTransferEvent());
                        }
                        break;
                    case TransferType.ExternalWarm:
                        {
                            var transferTargets = await dispatcher.CallTransferService.GetExternalTransferTargets(person.CompanyId, interview.SurveyId);
                            var currentTransferTarget = transferTargets.FirstOrDefault(x => x.TelephoneNumber == options.Resource);
                            if (currentTransferTarget == null)
                            {
                                await dispatcher.RaiseEventAsync(new FailedEvent(options, MessageFactory.CreateExternalNumberNotFoundError(options.Resource)));
                                return;
                            }

                            await dispatcher.RaiseEventAsync(new UpdateResourceEvent(currentTransferTarget.Hidden, currentTransferTarget.Description));
                            
                            var transferId = await InitializeExternalTransfer(dispatcher, person, call, interview, options);
                            await dispatcher.RaiseEventAsync(new InitializedEvent(transferId));
                        }
                        break;
                    default:
                        throw new Exception($"Unsupported transfer type '{options.Type}'.");
                }
            }
            catch (TelephonyException e)
            {
                await dispatcher.RaiseEventAsync(new FailedEvent(options, MessageFactory.CreateTelephonyProblemError(e.Result, "<undefined>")));
            }
        }

        private static async Task ConfigureTransfer(IDispatcher dispatcher, PersonInfo person, CallInfo call, ConnectionState state)
        {
            var dial = await dispatcher.ActiveDialService.GetByCallId(person.CompanyId, call.Id);

            await dispatcher.ActiveDialService.TransferSetConnectionState(person.CompanyId, person.Id, dial, state);
        }

        private static async Task CancelTransfer(IDispatcher dispatcher, CallCenterInfo callCenter,  PersonInfo person, CallInfo call, TransferOptions options)
        {
            var dial = await dispatcher.ActiveDialService.GetByCallId(person.CompanyId, call.Id);

            var transferId = dial.TransferId;

            await dispatcher.InterviewService.TransferCancel(person.CompanyId, callCenter, call, dial);
            
            await dispatcher.ActiveDialService.TransferCancel(person.CompanyId, person.Id, dial);

            await dispatcher.RaiseEventAsync(new CanceledEvent(options, transferId));
        }

        private static async Task CompleteTransfer(IDispatcher dispatcher, CallCenterInfo callCenter, PersonInfo person, CallInfo call, TransferOptions options)
        {
            var dial = await dispatcher.ActiveDialService.GetByCallId(person.CompanyId, call.Id);

            var transferId = dial.TransferId;

            if (options.Type == TransferType.InternalWarm || options.Type == TransferType.ExternalWarm)
                await dispatcher.InterviewService.TransferComplete(person.CompanyId, callCenter, call, dial);

            await dispatcher.ActiveDialService.TransferComplete(person.CompanyId, person.Id, dial);

            await dispatcher.RaiseEventAsync(new CompletedEvent(options, transferId));
        }

        private static async Task<string> InitializeInternalTransfer(IDispatcher dispatcher, CallCenterInfo callCenter, PersonInfo person, SurveyInfo survey, CallInfo call, InterviewInfo interview, TransferOptions options)
        {
            var dial = await dispatcher.ActiveDialService.GetByCallId(person.CompanyId, call.Id);

            var group = await dispatcher.PersonService.TryGetGroupByName(person.CompanyId, options.Resource);
            if (group == null || group.IsAdministrative)
            {
                await dispatcher.RaiseEventAsync(new FailedEvent(options, MessageFactory.CreateInterviewerGroupNotFoundError(options.Resource)));
                return null;
            }

            var connectionState = dispatcher.ActiveDialService.GetInitialConnectionState(options.Type);

            var consoleTransferState = CreateInitialTransferState(person, interview, connectionState, new TransferParticipant()
            {
                ParticipantType = ParticipantType.AgentGroup,
                Resource = group?.Name,
                DialingState = DialingState.Waiting,
                DialingStateOutcome = DialingStateOutcome.NotDefined
            });

            await dispatcher.ActiveDialService.TransferStart(person.CompanyId, person.Id, dial, options.Type, consoleTransferState);
            await dispatcher.ActiveDialService.TransferSetConnectionState(person.CompanyId, person.Id, dial, connectionState);

            //TODO: refactor
            switch (survey.DialingMode)
            {
                case DialingMode.Predictive:
                    await dispatcher.InterviewService.TransferCallAsync(person.CompanyId, callCenter, survey, call, dial, CallState.LoadedToDialerPredictively, group);
                    await dispatcher.ActiveDialService.TransferSetTarget(person.CompanyId, dial, TargetType.AgentGroup, group?.Id.ToString(),
                            group?.TransferBehavior == TransferGroupBehavior.DeliverCallsFromOtherSurvey, dispatcher);
                    break;
                case DialingMode.Automatic:
                case DialingMode.Preview:
                    await dispatcher.InterviewService.TransferCallAsync(person.CompanyId, callCenter, survey, call, dial, CallState.Scheduled, group);
                    break;
            }

            return dial.TransferId;
        }

        private static async Task<string> InitializeExternalTransfer(
            IDispatcher dispatcher, PersonInfo person, CallInfo call, InterviewInfo interview, TransferOptions options)
        {
            var dial = await dispatcher.ActiveDialService.GetByCallId(person.CompanyId, call.Id);

            var connectionState = dispatcher.ActiveDialService.GetInitialConnectionState(options.Type);

            var consoleTransferState = CreateInitialTransferState(person, interview, connectionState, new TransferParticipant()
            {
                ParticipantType = ParticipantType.External,
                Resource = options.Resource,
                DialingState = DialingState.Dialing,
                DialingStateOutcome = DialingStateOutcome.NotDefined
            });

            await dispatcher.ActiveDialService.TransferStart(person.CompanyId, person.Id, dial, options.Type, consoleTransferState);
            await dispatcher.ActiveDialService.TransferSetConnectionState(person.CompanyId, person.Id, dial, connectionState);
            await dispatcher.ActiveDialService.TransferSetTarget(person.CompanyId, dial, TargetType.External, options.Resource, false, dispatcher);

            return dial.TransferId;
        }

        private static ConsoleTransferState CreateInitialTransferState(PersonInfo person, InterviewInfo interview, ConnectionState connectionState, TransferParticipant target)
        {
            return new ConsoleTransferState()
            {
                ConnectionState = connectionState,
                Initiator = new TransferParticipant
                {
                    ParticipantType = ParticipantType.Agent,
                    Resource = person.Name,
                    DialingState = DialingState.Connected,
                    DialingStateOutcome = DialingStateOutcome.Connected
                },
                Respondent = new TransferParticipant
                {
                    ParticipantType = ParticipantType.External,
                    Resource = string.IsNullOrWhiteSpace(interview.RespondentName) ? interview.PhoneNumber : interview.RespondentName,
                    DialingState = DialingState.Connected,
                    DialingStateOutcome = DialingStateOutcome.Connected
                },
                Target = target
            };
        }
    }
}