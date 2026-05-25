using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Telephony;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands.Dialer
{
    public class SoftphoneClientLoginSucceedCommand : CommandController<SoftphoneClientLoginSucceedEvent>
    {
        public SoftphoneClientLoginSucceedCommand() : base("SoftphoneClientLoginSucceed") { }

        public override string GetEtag(ConsoleState state)
        {
            return "NoEtag";
        }

        public override bool CanExecute(ConsoleState state)
        {
            var operation = state.ActiveOperation() as LoginSoftphoneAgentOperationController.State;
            return operation != null;
        }

        public override bool Validate(ConsoleState state, SoftphoneClientLoginSucceedEvent evt)
        {
            return true;
        }
    }
}
