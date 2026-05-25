using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class UpdateBreakIntentEvent: IOperationCancelingIntentEvent, IActivityLoggableEvent
    {
        public int? BreakTypeId { get; set; }
        public bool Active => BreakTypeId != null;
        public string Description => $"UpdateBreakIntent[Active={Active}{(Active ? $", BreakTypeId={BreakTypeId}" :"")}]";

        public int ActivityEventTypeId => Active 
            ? ActivityEventType.PendingBreakSet 
            : ActivityEventType.PendingBreakCleared;

        public string ActivityEventName => Active 
            ? ActivityEventNames.PendingBreakSet 
            : ActivityEventNames.PendingBreakCleared;

        public Dictionary<string, string> GetActivityDetails()
        {
            var details = new Dictionary<string, string>();
            if (BreakTypeId.HasValue)
            {
                details["BreakTypeId"] = BreakTypeId.Value.ToString();
            }
            return details;
        }
    }
}
