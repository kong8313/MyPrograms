using Confirmit.CatiInterviewer.WorkflowEngine.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects
{
    public interface IEventWithDescription: IEvent
    {
        string Description { get; }
    }
}