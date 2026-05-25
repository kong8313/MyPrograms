using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class SoftphoneClientLoginSucceedEvent : IActivityLoggableEvent
    {
        public int ActivityEventTypeId => ActivityEventType.SoftphoneLoggedIn;
        public string ActivityEventName => ActivityEventNames.SoftphoneLoggedIn;

        public Dictionary<string, string> GetActivityDetails() => [];
    }
}
