using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands
{
    public class OpenendReviewCommand : CommandController<OpenendReviewEvent>
    {
        public OpenendReviewCommand() : base("OpenendReview") { }

        public override string GetEtag(ConsoleState state)
        {
            return (state.ActiveOperation() as InterviewingOperationController.State)?.Call.Id.ToString();
        }

        public override bool CanExecute(ConsoleState state)
        {
            return (state.ActiveOperation() as InterviewingOperationController.State)?.Reviewing == false;
        }

        public override bool Validate(ConsoleState state, OpenendReviewEvent evt)
        {
            return true;
        }
    }
}
