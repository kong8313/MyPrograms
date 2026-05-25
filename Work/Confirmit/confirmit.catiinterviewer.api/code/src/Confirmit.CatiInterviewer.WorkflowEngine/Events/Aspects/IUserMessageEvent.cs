using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects
{
    public interface IUserMessageEvent : IEventWithDescription
    {
        Message Message { get; }
    }
}
