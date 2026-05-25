using System.Linq;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands
{
    public class SetInterviewLanguageCommand : CommandController<SetInterviewLanguageEvent>
    {
        public SetInterviewLanguageCommand() : base("SetInterviewLanguage") { }

        public override string GetEtag(ConsoleState state)
        {
            return (state.ActiveOperation() as InterviewingOperationController.State)?.Call.Id.ToString();
        }

        public override bool CanExecute(ConsoleState state)
        {
            return state.ActiveOperation().Type == OperationType.Interviewing;
        }

        public override bool Validate(ConsoleState state, SetInterviewLanguageEvent evt)
        {
            var operation = state.ActiveOperation() as InterviewingOperationController.State;

            return operation?.SurveyLanguages.FirstOrDefault(x => x.Id == evt.InterviewLanguageId) != null;
        }
    }
}
