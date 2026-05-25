
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Common
{
    public interface IIntentEvent: IEventWithDescription
    {
        bool Active { get; }
    }
}
