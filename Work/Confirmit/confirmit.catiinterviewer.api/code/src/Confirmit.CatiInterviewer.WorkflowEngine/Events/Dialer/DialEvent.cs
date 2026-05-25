using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer
{
    public class DialEvent : IEventWithDescription, IActivityLoggableEvent
    {
        public string PhoneNumber { get; set; }
        public string DialingText { get; set; }
        public string Description => $"Dial[PhoneNumber={PhoneNumber}]";

        public int ActivityEventTypeId => ActivityEventType.CallDialed;
        public string ActivityEventName => ActivityEventNames.CallDialed;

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