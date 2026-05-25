using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.ConfigureTaskChoice;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands
{
    public class SelectSurveyCommand: CommandController<SelectSurveyEvent>
    {
        public SelectSurveyCommand() : base("SelectSurvey")
        {
        }

        public override string GetEtag(ConsoleState state)
        {
            return "NoEtag";
        }

        public override bool CanExecute(ConsoleState state)
        {
            return (state.ActiveOperation() as SelectingSurveyOperationController.State)?.InProcess == false;
        }

        public override bool Validate(ConsoleState state, SelectSurveyEvent evt)
        {
            return true;
        }
    }
}
