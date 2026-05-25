using System;
using System.Collections.Generic;
using System.Text;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class ConfigureTelephonyEvent : IEventWithDescription
    {
        public bool Disable { get; set; }
        public string ExtensionNumber { get; set; }
        public string Description => Disable? $"DisableTelephony":$"EnableTelephony[ExtensionNumber={ExtensionNumber}]";
    }
}
