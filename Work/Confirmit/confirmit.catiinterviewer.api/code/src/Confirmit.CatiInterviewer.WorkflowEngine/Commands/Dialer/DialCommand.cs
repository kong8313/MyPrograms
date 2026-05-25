using System.Reflection.Metadata.Ecma335;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands.Dialer
{
    public class DialCommand : CommandController<DialEvent>
    {
        public DialCommand() : base("Dial") { }

        public override string GetEtag(ConsoleState state)
        {
            return (state.ActiveOperation() as InterviewingOperationController.State)?.Call.Id.ToString();
        }

        public override bool CanExecute(ConsoleState state)
        {
            var operation = state.ActiveOperation() as InterviewingOperationController.State;
            return state.Telephony.Dialer != null &&
                   operation != null &&
                   operation.Reviewing == false &&
                   operation.SubOperation == null &&
                   (
                       operation.CallType == CallTypes.Inbound ||
                       ConsoleStateReader.GetDialingMode(state) == DialingMode.Preview
                   );
        }

        public override bool Validate(ConsoleState state, DialEvent evt)
        {
            return true;
        }
    }
}