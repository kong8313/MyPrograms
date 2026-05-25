using System;
using System.Collections.Generic;
using System.Text;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands
{
    public class CompleteInterviewCommand : CommandController<CompleteInterviewEvent>
    {
        public CompleteInterviewCommand() : base("CompleteInterview"){}

        public override string GetEtag(ConsoleState state)
        {
            return (state.ActiveOperation() as InterviewingOperationController.State)?.Call.Id.ToString();
        }

        public override bool CanExecute(ConsoleState state)
        {
            return state.ActiveOperation() is InterviewingOperationController.State;
        }

        public override bool Validate(ConsoleState state, CompleteInterviewEvent evt)
        {
            return true;
        }
    }
}
