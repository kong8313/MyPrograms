using System.Collections.Generic;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class UpdateConnectionStateEvent : IEventWithDescription, IActivityLoggableEvent
    {
        public string ConnectionId { get; set; }
        public bool Connected { get; set; }
        public string MessageBrokerRoutingKey { get; set; }
        public string Description => $"UpdateClientConnectionState[Connected={Connected}, ConnectionId={ConnectionId}, MessageBrokerRoutingKey={MessageBrokerRoutingKey}]";

        public int ActivityEventTypeId => Connected 
            ? ActivityEventType.ClientWebsocketConnected 
            : ActivityEventType.ClientWebsocketDisconnected;

        public string ActivityEventName => Connected 
            ? ActivityEventNames.ClientWebsocketConnected 
            : ActivityEventNames.ClientWebsocketDisconnected;

        public Dictionary<string, string> GetActivityDetails()
        {
            return new Dictionary<string, string>
            {
                ["ConnectionId"] = ConnectionId,
                ["MessageBrokerRoutingKey"] = MessageBrokerRoutingKey ?? string.Empty
            };
        }
    }
}