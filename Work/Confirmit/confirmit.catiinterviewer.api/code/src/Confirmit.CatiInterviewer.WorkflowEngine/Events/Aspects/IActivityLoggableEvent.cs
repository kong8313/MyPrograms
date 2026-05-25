using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects
{
    public interface IActivityLoggableEvent : IEvent
    {
        int ActivityEventTypeId { get; }
        string ActivityEventName { get; }
        Dictionary<string, string> GetActivityDetails();
    }
}
