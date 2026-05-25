using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands.Dialer
{
    public class TransferCompleteCommand : CommandController<TransferCompleteEvent>
    {
        public TransferCompleteCommand() : base("TransferComplete") { }

        public override string GetEtag(ConsoleState state)
        {
            return (state.ActiveOperation() as InterviewingOperationController.State)?.Call.Id.ToString();
        }

        public override bool CanExecute(ConsoleState state)
        {
            var operation = state.ActiveOperation() as InterviewingOperationController.State;
            return state.Telephony.Dialer != null &&
                   operation != null &&
                   operation.SubOperation != null &&
                   operation.SubOperation.Type == OperationType.OutgoingTransfer;
        }

        public override bool Validate(ConsoleState state, TransferCompleteEvent evt)
        {
            return true;
        }
    }
}