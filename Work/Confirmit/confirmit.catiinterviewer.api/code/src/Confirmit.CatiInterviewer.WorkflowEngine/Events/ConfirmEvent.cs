using System;
using System.Collections.Generic;
using System.Text;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public enum ConfirmOption
    {
        ContinueWithoutDialer,
        Retry,
        Logout,
        Cancel
    }

    public class ConfirmEvent : IEventWithDescription
    {
        public ConfirmOption Option { get; set; }
        public string Description => $"Confirm[{Option.ToString()}]";

    }
}
