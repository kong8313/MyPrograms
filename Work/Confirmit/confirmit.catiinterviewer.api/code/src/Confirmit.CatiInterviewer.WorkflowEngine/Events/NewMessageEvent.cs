using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class NewMessageEvent : IEventWithDescription
    {
        public string SupervisorName { get; set; }
        public string Message { get; set; }
        public string Description => $"NewMessage[SupervisorName={SupervisorName}]";
    }
}
