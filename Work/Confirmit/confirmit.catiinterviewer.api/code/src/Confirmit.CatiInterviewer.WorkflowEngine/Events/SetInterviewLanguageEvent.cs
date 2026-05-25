using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class SetInterviewLanguageEvent : IEventWithDescription
    {
        public int? InterviewLanguageId { get; set; }
        public string Description => $"SetInterviewLanguage[InterviewLanguageId={InterviewLanguageId}]";
    }
}