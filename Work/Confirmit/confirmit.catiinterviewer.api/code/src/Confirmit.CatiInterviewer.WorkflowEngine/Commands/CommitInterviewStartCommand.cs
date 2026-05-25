using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands
{
    public class CommitInterviewStartCommand : CommandController<CommitInterviewStartEvent>
    {
        public CommitInterviewStartCommand() : base("CommitInterviewStart") { }

        public override string GetEtag(ConsoleState state)
        {
            return (state.ActiveOperation() as InterviewingOperationController.State)?.Call.Id.ToString();
        }

        public override bool CanExecute(ConsoleState state)
        {
            if (state.ActiveOperation().Type != OperationType.Interviewing)
                return false;

            var operation = state.ActiveOperation() as InterviewingOperationController.State;
            return operation?.InterviewUrl?.Contains(InterviewUrlBuilder.ReloadParameter) == false;
        }

        public override bool Validate(ConsoleState state, CommitInterviewStartEvent evt)
        {
            return true;
        }
    }
}
