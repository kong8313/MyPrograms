using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Telephony;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Commands
{
    class ConfigureTelephonyCommand : CommandController<ConfigureTelephonyEvent>
    {
        public ConfigureTelephonyCommand() : base("ConfigureTelephony")
        {
        }

        public override string GetEtag(ConsoleState state)
        {
            return "NoEtag";
        }

        public override bool CanExecute(ConsoleState state)
        {
            return state.ActiveOperation() is EditTelephonyConfigurationOperationController.State;
        }

        public override bool Validate(ConsoleState state, ConfigureTelephonyEvent evt)
        {
            return true;
        }
    }
}
