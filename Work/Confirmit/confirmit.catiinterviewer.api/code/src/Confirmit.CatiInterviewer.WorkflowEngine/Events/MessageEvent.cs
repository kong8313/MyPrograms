using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class MessageEvent: IUserMessageEvent
    {
        public Message Message { get; set; }
        public string Description => $"UserMessage[{Message?.MessageCode}]";
    }
}
