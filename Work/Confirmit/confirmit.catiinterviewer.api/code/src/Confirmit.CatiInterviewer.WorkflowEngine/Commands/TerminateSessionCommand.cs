using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.ConfigureTaskChoice;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands
{
    public class TerminateSessionCommand : CommandController<TerminateSessionEvent>
    {
        public TerminateSessionCommand() : base("TerminateSession") { }

        public override string GetEtag(ConsoleState state)
        {
            return "NoEtag";
        }

        public override bool CanExecute(ConsoleState state)
        {
            return true;
        }

        public override bool Validate(ConsoleState state, TerminateSessionEvent evt)
        {
            return true;
        }
    }
}
