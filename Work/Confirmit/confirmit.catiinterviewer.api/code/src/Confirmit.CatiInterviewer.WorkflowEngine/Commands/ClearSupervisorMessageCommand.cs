using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands
{
    class ClearSupervisorMessageCommand : CommandController<ClearSupervisorMessageEvent>
    {
        public ClearSupervisorMessageCommand() : base("ClearSupervisorMessage")
        {
        }

        public override string GetEtag(ConsoleState state)
        {
            return state.SupervisorMessage?.Id.ToString();
        }

        public override bool CanExecute(ConsoleState state)
        {
            return true;
        }

        public override bool Validate(ConsoleState state, ClearSupervisorMessageEvent evt)
        {
            return true;
        }
    }
}
