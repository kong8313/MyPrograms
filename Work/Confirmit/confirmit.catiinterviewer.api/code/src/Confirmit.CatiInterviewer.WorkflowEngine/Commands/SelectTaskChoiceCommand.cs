using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Extensions;
using Confirmit.CatiInterviewer.WorkflowEngine.State;


namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands
{
    class SelectTaskChoiceCommand : CommandController<SelectTaskChoiceEvent>
    {
        public SelectTaskChoiceCommand() : base("SelectTaskChoice") { }

        public override string GetEtag(ConsoleState state)
        {
            return "NoEtag";
        }

        public override bool CanExecute(ConsoleState state)
        {
            return state.Person.TaskChoicePermissions > 0 && state.ActiveOperation().Type == OperationType.SelectingTaskChoice;
        }

        public override bool Validate(ConsoleState state, SelectTaskChoiceEvent evt)
        {
            return state.Person.TaskChoicePermissions.HasFlag(evt.TaskChoice.CovertToTaskChoicePermissions());
        }
    }
}
