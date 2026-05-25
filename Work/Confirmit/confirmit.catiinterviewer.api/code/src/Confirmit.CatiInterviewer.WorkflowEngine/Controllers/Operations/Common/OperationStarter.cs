using Confirmit.CatiInterviewer.WorkflowEngine.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common
{
    public interface IOperationStarter<out TState> where TState : ConsoleOperationState
    {
        TState Start(IScheduler scheduler);
    }

    public class OperationStarter<TState>: IOperationStarter<TState> where TState : ConsoleOperationState, new() 
    {
        public IEvent StartEvent;

        public OperationStarter(IEvent startEvent)
        {
            StartEvent = startEvent;
        }

        public TState Start(IScheduler scheduler)
        {
            scheduler.Schedule(StartEvent);
            return new TState();
        }
    }
}