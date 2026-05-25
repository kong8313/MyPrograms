using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Telephony;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands.Dialer
{
    class SoftphoneClientLoginFailedCommand : CommandController<SoftphoneClientLoginFailedEvent>
    {
        public SoftphoneClientLoginFailedCommand() : base("SoftphoneClientLoginFailed") { }

        public override string GetEtag(ConsoleState state)
        {
            return "NoEtag";
        }

        public override bool CanExecute(ConsoleState state)
        {
            var operation = state.ActiveOperation() as LoginSoftphoneAgentOperationController.State;
            return operation != null;
        }

        public override bool Validate(ConsoleState state, SoftphoneClientLoginFailedEvent evt)
        {
            return true;
        }
    }
}
