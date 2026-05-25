using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands.Dialer
{
    public class ConfirmSubOperationCommand : CommandController<ConfirmSubOperationEvent>
    {
        public ConfirmSubOperationCommand() : base("ConfirmSubOperation") { }

        public override string GetEtag(ConsoleState state)
        {
            return (state.ActiveOperation() as InterviewingOperationController.State)?.Call.Id.ToString();
        }

        public override bool CanExecute(ConsoleState state)
        {
            return (state.ActiveOperation() as InterviewingOperationController.State)?.SubOperation?.Type ==
                   OperationType.ConfirmOperationResult;
        }

        public override bool Validate(ConsoleState state, ConfirmSubOperationEvent evt)
        {
            return true;
        }
    }
}