using System;
using System.Collections.Generic;
using System.Text;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.LookupInterview;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands
{
    class CreateInterviewCommand : CommandController<CreateInterviewEvent>
    {
        public CreateInterviewCommand() : base("CreateInterview")
        {
        }

        public override string GetEtag(ConsoleState state)
        {
            return (state.ActiveOperation() as SelectingInterviewOperationController.State)?.Guid.ToString();
        }

        public override bool CanExecute(ConsoleState state)
        {
            return (state.ActiveOperation() as SelectingInterviewOperationController.State)?.InProcess == false;
        }

        public override bool Validate(ConsoleState state, CreateInterviewEvent evt)
        {
            return true;
        }
    }
}
