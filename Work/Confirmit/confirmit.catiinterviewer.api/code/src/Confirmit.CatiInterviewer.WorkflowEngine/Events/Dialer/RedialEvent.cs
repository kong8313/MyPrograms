using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer
{
    public class RedialEvent : IEventWithDescription, IActivityLoggableEvent
    {
        public string PhoneNumber { get; set; }
        public string Description => $"Redial[PhoneNumber={PhoneNumber}]";

        public int ActivityEventTypeId => ActivityEventType.CallRedialed;
        public string ActivityEventName => ActivityEventNames.CallRedialed;

        public Dictionary<string, string> GetActivityDetails()
        {
            var details = new Dictionary<string, string>();
            
            if (!string.IsNullOrEmpty(PhoneNumber))
            {
                details["PhoneNumber"] = PhoneNumber;
            }
            
            return details;
        }
    }
}