using System;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common
{
    public abstract class BaseOperationController<TState> : IOperationStateController
        where TState : ConsoleOperationState, new()
    {
        protected BaseOperationController(OperationType type)
        {
            Type = type;
            StateType = typeof(TState);
        }

        public OperationType Type { get; }
        public Type StateType { get; }

        public virtual void Reduce(ConsoleState state, ConsoleOperationState operation, IEvent evt,
            IScheduler scheduler)
        {
            if (operation is TState typedOperation)
            {
                Reduce(state, typedOperation, evt, scheduler);
            }
        }

        public abstract void Reduce(ConsoleState state, TState operation, IEvent evt, IScheduler scheduler);
    }
}
