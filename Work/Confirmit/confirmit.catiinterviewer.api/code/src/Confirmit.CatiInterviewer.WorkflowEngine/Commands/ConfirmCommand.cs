using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands
{
    class ConfirmCommand : CommandController<ConfirmEvent>
    {
        public ConfirmCommand() : base("Confirm")
        {
        }

        public override string GetEtag(ConsoleState state)
        {
            return (state.ActiveOperation() as ConfirmOperationController.State)?.Incident;
        }

        public override bool CanExecute(ConsoleState state)
        {
            return state.ActiveOperation() is ConfirmOperationController.State;
        }

        public override bool Validate(ConsoleState state, ConfirmEvent evt)
        {
            return (state.ActiveOperation() as ConfirmOperationController.State)?.Options.Contains(evt.Option) ?? false;
        }
    }
}
