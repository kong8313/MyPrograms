using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class UpdateTaskChoiceIntentEvent : IOperationCancelingIntentEvent, IActivityLoggableEvent
    {
        public bool UpdateTaskChoiceIntent { get; set; }

        public bool Active => UpdateTaskChoiceIntent;
        public string Description => $"UpdateTaskChoiceIntent[Active={Active}]";

        public int ActivityEventTypeId => UpdateTaskChoiceIntent 
            ? ActivityEventType.PendingInterviewModeChangeSet 
            : ActivityEventType.PendingInterviewModeChangeCleared;

        public string ActivityEventName => UpdateTaskChoiceIntent 
            ? ActivityEventNames.PendingInterviewModeChangeSet 
            : ActivityEventNames.PendingInterviewModeChangeCleared;

        public Dictionary<string, string> GetActivityDetails()
        {
            return [];
        }
    }
}
