using System.Reflection.Metadata.Ecma335;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands.Dialer
{
    public class TransferStartCommand : CommandController<TransferStartEvent>
    {
        public TransferStartCommand() : base("TransferStart") { }

        public override string GetEtag(ConsoleState state)
        {
            return (state.ActiveOperation() as InterviewingOperationController.State)?.Call.Id.ToString();
        }

        public override bool CanExecute(ConsoleState state)
        {
            var operation = state.ActiveOperation() as InterviewingOperationController.State;
            return state.Telephony.Dialer != null &&
                   operation != null &&
                   operation.Reviewing == false &&
                   operation.SubOperation == null &&
                   operation.TelephoneConnection == DialConnectionState.Connected &&
                   state.Settings.EnableCallTransfer;
        }

        public override bool Validate(ConsoleState state, TransferStartEvent evt)
        {
            return true;
        }
    }
}