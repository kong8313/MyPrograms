using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class UpdateLogoutIntentEvent : IOperationCancelingIntentEvent, IActivityLoggableEvent
    {
        public UpdateLogoutIntentEvent(bool logoutIntent)
        {
            LogoutIntent = logoutIntent;
        }

        public bool LogoutIntent { get; }

        public bool Active => LogoutIntent;
        public string Description => $"UpdateLogoutIntent[Active={Active}]";

        public int ActivityEventTypeId => LogoutIntent 
            ? ActivityEventType.PendingLogoutSet 
            : ActivityEventType.PendingLogoutCleared;
        
        public string ActivityEventName => LogoutIntent 
            ? ActivityEventNames.PendingLogoutSet 
            : ActivityEventNames.PendingLogoutCleared;

        public Dictionary<string, string> GetActivityDetails() => [];
    }
}