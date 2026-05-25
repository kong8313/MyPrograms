using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class LogoutEvent : IActivityLoggableEvent
    {
        public int ActivityEventTypeId => ActivityEventType.InterviewerLoggedOut;
        public string ActivityEventName => ActivityEventNames.LoggedOut;

        public Dictionary<string, string> GetActivityDetails() => [];
    }
}