using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands
{
    class UpdateBreakIntentCommand: CommandController<UpdateBreakIntentEvent>
    {
        public UpdateBreakIntentCommand() : base("UpdateBreakIntent") {}

        public override string GetEtag(ConsoleState state)
        {
            return "NoEtag";
        }

        public override bool CanExecute(ConsoleState state)
        {
            return true;
        }

        public override bool Validate(ConsoleState state, UpdateBreakIntentEvent evt)
        {
            if (evt.BreakTypeId == null)
            {
                return true;
            }

            return state.Settings.BreakTypes.Any(x => x.Id == evt.BreakTypeId);
        }
    }
}
