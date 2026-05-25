using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common
{
    public abstract class BaseWorkflowController<TState> : BaseOperationController<TState>
        where TState : ConsoleWorkflowState, new()
    {
        public override void Reduce(ConsoleState state, ConsoleOperationState operation, IEvent evt,
            IScheduler scheduler)
        {
            if (operation is TState workflow)
            {
                if (workflow.Operation != null)
                {
                    ConsoleWorkflowController.Controllers.Get(workflow.Operation.Type).Reduce(state, workflow.Operation, evt, scheduler);
                }


                Reduce(state, workflow, evt, scheduler);
            }
        }

        protected BaseWorkflowController(OperationType type) : base(type) { }
    }
}