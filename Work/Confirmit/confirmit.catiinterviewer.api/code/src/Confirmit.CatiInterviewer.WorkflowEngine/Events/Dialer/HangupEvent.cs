using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer
{
    public class HangupEvent : IActivityLoggableEvent
    {
        public int ActivityEventTypeId => ActivityEventType.CallHangup;
        public string ActivityEventName => ActivityEventNames.CallHangup;

        public Dictionary<string, string> GetActivityDetails() => [];
    }
}