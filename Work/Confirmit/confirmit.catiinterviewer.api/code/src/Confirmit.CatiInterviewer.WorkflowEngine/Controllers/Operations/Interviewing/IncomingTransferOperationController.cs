using System.Text.Json;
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
    public class IncomingTransferOperationController : BaseOperationController<IncomingTransferOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
            public DeliveredInterviewInfo Data { get; set; }
            public string TransferId { get; set; }
            public bool Initialized { get; set; }
            public bool Pending { get; set; }
            public bool HasPendingFinishEvent { get; set; }
            public ConnectionState ConnectionState { get; set; }
            public TransferParticipant Initiator { get; set; }
            public TransferParticipant Respondent { get; set; }
            public TransferParticipant Target { get; set; }
        }

        public class StartEvent : IEvent
        {
            public DeliveredInterviewInfo Data { get; set; }

            public StartEvent(DeliveredInterviewInfo data)
            {
                Data = data;
            }
        }

        public class SynchronizedEvent : IEvent
        {
            public ConsoleTransferState State { get; set; }
        }

        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class CompletedEvent : ISerializableOperationResultEvent
        {
            public DeliveredInterviewInfo Data { get; set; }
            public ConnectionState ConnectionState { get; set; }
            public TransferParticipant Initiator { get; set; }
            public TransferParticipant Respondent { get; set; }
            public TransferParticipant Target { get; set; }

            public CompletedEvent() { }
        }

        public class CanceledEvent : IEvent
        {
            public DeliveredInterviewInfo Data { get; set; }

            public CanceledEvent(DeliveredInterviewInfo data)
            {
                Data = data;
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

        public IncomingTransferOperationController() : base(WorkflowEngine.Common.OperationType.IncomingTransfer)
        {
        }

        public static OperationStarter<State> Create(DeliveredInterviewInfo data)
        {
            return new OperationStarter<State>(new StartEvent(data));
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    operation.Data = e.Data;
                    operation.TransferId = e.Data.ActiveDial.TransferId;
                    operation.Pending = true;
                    operation.HasPendingFinishEvent = false;
                    if (operation.Data.ActiveDial?.JsonTransferState != null)
                    {
                        var transferState =
                            JsonSerializer.Deserialize<ConsoleTransferState>(operation.Data.ActiveDial.JsonTransferState);
                        operation.ConnectionState = transferState.ConnectionState ?? ConnectionState.NotDefined;
                        operation.Respondent = transferState.Respondent;
                        operation.Initiator = transferState.Initiator;
                        operation.Target = transferState.Target;
                    }
                    scheduler.Schedule("SyncTransferState", SyncTransferState, state, operation);
                    break;
                case SynchronizedEvent e:
                    operation.Initialized = true;
                    operation.ConnectionState = e.State.ConnectionState ?? operation.ConnectionState;
                    operation.Initiator = e.State.Initiator;
                    operation.Target = e.State.Target;
                    operation.Respondent = e.State.Respondent;

                    if (operation.HasPendingFinishEvent)
                    {
                        operation.Pending = true;
                        operation.HasPendingFinishEvent = false;
                        scheduler.Schedule("SyncTransferState", SyncTransferState, state, operation);
                    }
                    else
                    {
                        operation.Pending = false;
                    }
                    break;
                case TransferStateEvent e:
                    if (e.TransferId == operation.TransferId)
                    {
                        // Skip stale TransferState events that would revert Target from Agent back to AgentGroup.
                        if (operation.Target?.ParticipantType == ParticipantType.Agent &&
                            e.Target?.ParticipantType == ParticipantType.AgentGroup)
                        {
                            break;
                        }
                        operation.Initialized = true;
                        operation.ConnectionState = e.ConnectionState ?? operation.ConnectionState;
                        operation.Initiator = e.Initiator;
                        operation.Target = e.Target;
                        operation.Respondent = e.Respondent;
                    }
                    break;
                case TransferFinishEvent e:
                    if (!operation.Pending)
                    {
                        operation.Pending = true;
                        operation.HasPendingFinishEvent = false;
                        scheduler.Schedule("SyncTransferState", SyncTransferState, state, operation);
                    }
                    else
                        operation.HasPendingFinishEvent = true;
                    break;
            }
        }

        private async Task SyncTransferState(IDispatcher dispatcher, ConsoleState state, State operation)
        {
            try
            {
                var dial = await dispatcher.ActiveDialService.GetByCallId(dispatcher.CompanyId, operation.Data.Call.Id);

                if (dial?.TransferId == operation.TransferId && dial?.MainPersonId == 0)
                {
                    await dispatcher.ActiveDialService.TransferConfirm(dispatcher.CompanyId, dispatcher.PersonId,
                        dial);
                    await dispatcher.RaiseEventAsync(new CompletedEvent
                    {
                        Data = operation.Data,
                        ConnectionState = operation.ConnectionState,
                        Initiator = operation.Initiator,
                        Respondent = operation.Respondent,
                        Target = operation.Target
                    });

                    if (state.Person.IsIvrAgent())
                    {
                        await dispatcher.RaiseEventAsync(new IvrTransferConfirmEvent());
                    }
                }
                else if (dial?.TransferId != operation.TransferId)
                {
                    await dispatcher.RaiseEventAsync(new CanceledEvent(operation.Data));
                }
                else
                {
                    ConsoleTransferState transferState = JsonSerializer.Deserialize<ConsoleTransferState>(dial.JsonTransferState);

                    await dispatcher.RaiseEventAsync(new SynchronizedEvent()
                    {
                        State = transferState
                    });
                }

            }
            catch (TelephonyException e)
            {
                await dispatcher.RaiseEventAsync(new FailedEvent(e.Result));
            }
        }
    }
}
