using System.Reflection.Metadata.Ecma335;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands.Dialer
{
    public class TransferCancelCommand : CommandController<TransferCancelEvent>
    {
        public TransferCancelCommand() : base("TransferCancel") { }

        public override string GetEtag(ConsoleState state)
        {
            return (state.ActiveOperation() as InterviewingOperationController.State)?.Call.Id.ToString();
        }

        public override bool CanExecute(ConsoleState state)
        {
            return state.Telephony.Dialer != null &&
                   state.ActiveOperation() is InterviewingOperationController.State interviewing &&
                   interviewing?.SubOperation is OutgoingTransferOperationController.State operation &&
                   operation.Initialized;
        }

        public override bool Validate(ConsoleState state, TransferCancelEvent evt)
        {
            return true;
        }
    }
}