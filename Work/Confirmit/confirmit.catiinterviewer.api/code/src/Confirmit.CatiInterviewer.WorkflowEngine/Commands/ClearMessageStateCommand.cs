using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands
{
    class ClearMessageStateCommand : CommandController<ClearMessageStateEvent>
    {
        public ClearMessageStateCommand() : base("ClearMessageState")
        {
        }

        public override string GetEtag(ConsoleState state)
        {
            return "NoEtag";
        }

        public override bool CanExecute(ConsoleState state)
        {
            return true;
        }

        public override bool Validate(ConsoleState state, ClearMessageStateEvent evt)
        {
            return true;
        }
    }
}
