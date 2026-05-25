using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class CreateInterviewEvent : IActivityLoggableEvent
    {
        public string ProjectId { get; set; }

        public int ActivityEventTypeId => ActivityEventType.InterviewCreated;
        public string ActivityEventName => ActivityEventNames.InterviewCreated;

        public Dictionary<string, string> GetActivityDetails()
        {
            return new Dictionary<string, string>
            {
                ["ProjectId"] = ProjectId ?? string.Empty
            };
        }
    }
}
