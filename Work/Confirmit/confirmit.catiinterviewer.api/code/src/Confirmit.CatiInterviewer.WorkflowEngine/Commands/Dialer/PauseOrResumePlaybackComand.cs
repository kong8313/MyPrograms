using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands.Dialer
{
    class PauseOrResumePlaybackComand : CommandController<PauseOrResumePlaybackEvent>
    {
        public PauseOrResumePlaybackComand() : base("PauseOrResumePlayback") { }

        public override string GetEtag(ConsoleState state)
        {
            return "NoEtag";
        }

        public override bool CanExecute(ConsoleState state)
        {
            var operation = state.ActiveOperation() as InterviewingOperationController.State;
            return state.Telephony.Dialer != null &&
                   state.Telephony.Dialer.IsPauseOrResumePlaybackSupported &&
                   operation != null &&
                   operation.Reviewing == false;
        }

        public override bool Validate(ConsoleState state, PauseOrResumePlaybackEvent evt)
        {
            return true;
        }
    }
}