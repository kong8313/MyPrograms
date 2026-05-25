using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class OpenendReviewEvent : IActivityLoggableEvent
    {
        public int ActivityEventTypeId => ActivityEventType.OpenEndReviewStarted;
        public string ActivityEventName => ActivityEventNames.OpenEndReviewStarted;

        public Dictionary<string, string> GetActivityDetails() => [];
    }
}