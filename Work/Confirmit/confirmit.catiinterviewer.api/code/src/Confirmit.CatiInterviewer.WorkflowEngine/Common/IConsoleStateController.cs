using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Common
{
    public interface IStateController<in TState>
    {
        void Reduce(TState state, IEvent evt, IScheduler scheduler);
    }

    public interface IConsoleStateController : IStateController<ConsoleState>
    {
    }
}