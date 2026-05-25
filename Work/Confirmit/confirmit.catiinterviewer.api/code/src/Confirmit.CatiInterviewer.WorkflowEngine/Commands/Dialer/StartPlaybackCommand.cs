using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands.Dialer
{
    public class StartPlaybackCommand : CommandController<StartPlaybackEvent>
    {
        public StartPlaybackCommand() : base("StartPlayback") { }

        public override string GetEtag(ConsoleState state)
        {
            return "NoEtag";
        }

        public override bool CanExecute(ConsoleState state)
        {
            var operation = state.ActiveOperation() as InterviewingOperationController.State;
            return state.Telephony.Dialer != null &&
                   operation != null &&
                   operation.Reviewing == false;
        }

        public override bool Validate(ConsoleState state, StartPlaybackEvent evt)
        {
            return !string.IsNullOrEmpty(evt.SoundFileName);
        }
    }
}
