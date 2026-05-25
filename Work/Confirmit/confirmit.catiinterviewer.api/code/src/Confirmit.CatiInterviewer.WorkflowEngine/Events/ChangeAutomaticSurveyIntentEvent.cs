using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class ChangeAutomaticSurveyIntentEvent : IIntentEvent, IActivityLoggableEvent
    {
        public int NewSurveyId { get; set; }

        public bool Active => true;
        public string Description => $"CompleteInterview[NewSurveyId={NewSurveyId}, Active={Active}]";

        public ChangeAutomaticSurveyIntentEvent(int newSurveyId)
        {
            NewSurveyId = newSurveyId;
        }

        public int ActivityEventTypeId => ActivityEventType.AutomaticSurveyChanged;
        public string ActivityEventName => ActivityEventNames.AutomaticSurveyChanged;

        public Dictionary<string, string> GetActivityDetails()
        {
            return new Dictionary<string, string>
            {
                ["NewSurveyId"] = NewSurveyId.ToString()
            };
        }
    }
}
