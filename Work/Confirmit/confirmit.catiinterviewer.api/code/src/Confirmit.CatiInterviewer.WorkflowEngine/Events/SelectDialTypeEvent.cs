using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events;

public class SelectDialTypeEvent : IEventWithDescription, IActivityLoggableEvent
{
    public DialType DialType { get; set; }
    public string Description => $"SelectDialType[{DialType.ToString()}]";

    public int ActivityEventTypeId => ActivityEventType.DialTypeSelected;
    public string ActivityEventName => ActivityEventNames.DialTypeSelected;

    public Dictionary<string, string> GetActivityDetails()
    {
        return new Dictionary<string, string> { ["DialType"] = DialType.ToString() };
    }
}