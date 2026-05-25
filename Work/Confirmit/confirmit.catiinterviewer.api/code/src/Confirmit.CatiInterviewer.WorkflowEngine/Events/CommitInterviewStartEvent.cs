using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class CommitInterviewStartEvent : IActivityLoggableEvent
    {
        public int ActivityEventTypeId => ActivityEventType.InterviewFirstPageLoaded;
        public string ActivityEventName => ActivityEventNames.InterviewFirstPageLoaded;

        public Dictionary<string, string> GetActivityDetails() => [];
    }
}