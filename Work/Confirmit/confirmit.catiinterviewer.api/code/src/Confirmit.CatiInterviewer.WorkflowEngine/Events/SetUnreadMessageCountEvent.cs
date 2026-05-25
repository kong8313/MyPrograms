using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    class SetUnreadMessageCountEvent : IEventWithDescription
    {
        public int UnreadMessageCount { get; set; }
        public string Description => $"SetUnreadMessageCount[UnreadMessageCount={UnreadMessageCount}]";
    }
}
