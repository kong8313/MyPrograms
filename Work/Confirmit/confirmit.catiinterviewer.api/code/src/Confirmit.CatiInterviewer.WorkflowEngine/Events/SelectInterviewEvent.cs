using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class SelectInterviewEvent : IActivityLoggableEvent
    {
        public string ProjectId { get; set; }
        public int InterviewId { get; set; }

        public int ActivityEventTypeId => ActivityEventType.InterviewSelected;
        public string ActivityEventName => ActivityEventNames.ManualInterviewSelected;

        public Dictionary<string, string> GetActivityDetails()
        {
            return new Dictionary<string, string> { ["InterviewId"] = InterviewId.ToString() };
        }
    }
}