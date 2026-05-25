using System.Collections.Generic;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer
{
    public class TransferConfigureEvent : IEventWithDescription, IActivityLoggableEvent
    {
        public ConnectionState ConnectionState { get; set; }
        public string Description => $"TransferConfigure[ConnectionState={ConnectionState.ToString()}]";

        public int ActivityEventTypeId => ActivityEventType.TransferConnectionStateSet;
        public string ActivityEventName => ActivityEventNames.TransferConnectionStateSet;

        public Dictionary<string, string> GetActivityDetails()
        {
            return new Dictionary<string, string>
            {
                ["ConnectionState"] = ConnectionState.ToString()
            };
        }
    }
}