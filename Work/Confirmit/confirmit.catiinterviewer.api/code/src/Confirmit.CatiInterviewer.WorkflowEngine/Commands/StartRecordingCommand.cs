using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands
{
    public class StartRecordingCommand : CommandController<RecordingController.StartEvent>
    {
        public StartRecordingCommand() : base("StartRecording") { }

        public override string GetEtag(ConsoleState state)
        {
            return (state.ActiveOperation() as InterviewingOperationController.State)?.Call.Id.ToString();
        }

        public override bool CanExecute(ConsoleState state)
        {
            return state.ActiveOperation() is InterviewingOperationController.State;
        }

        public override bool Validate(ConsoleState state, RecordingController.StartEvent evt)
        {
            return true;
        }
    }
}