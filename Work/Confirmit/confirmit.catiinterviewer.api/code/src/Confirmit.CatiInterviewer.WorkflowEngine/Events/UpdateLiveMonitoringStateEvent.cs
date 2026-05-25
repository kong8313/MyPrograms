using System;
using System.Collections.Generic;
using System.Text;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class UpdateLiveMonitoringStateEvent: IEventWithDescription
    {
        public bool Started { get; set; }
        public long? SessionId { get; set; }
        
        public string Description => $"UpdateLiveMonitoringState[Started={Started}, SessionId={SessionId}]";
    }
}
