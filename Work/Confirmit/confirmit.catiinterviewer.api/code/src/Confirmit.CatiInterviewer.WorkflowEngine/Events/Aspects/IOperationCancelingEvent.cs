using Confirmit.CatiInterviewer.WorkflowEngine.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects
{
    public interface IOperationCancelingEvent : IEvent
    {
        bool Active { get; }
    }
}