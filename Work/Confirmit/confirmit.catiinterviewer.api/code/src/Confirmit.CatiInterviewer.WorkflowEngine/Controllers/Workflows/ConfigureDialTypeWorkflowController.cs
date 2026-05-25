using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.ConfigureDialType;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows;

public class ConfigureDialTypeWorkflowController: BaseWorkflowController<ConfigureDialTypeWorkflowController.State>
{
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleWorkflowState { }

        public class StartEvent : IEvent { }

        public class CanceledEvent : IEvent { }
        public class CompletedEvent : IEvent { }

        public static OperationStarter<State> Create()
        {
            return new OperationStarter<State>(new StartEvent());
        }

        public ConfigureDialTypeWorkflowController() : base(Common.OperationType.ConfigureDialTypeWorkflow)
        {
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent _:
                    operation.Operation = SelectingDialTypeOperationController.Create().Start(scheduler);
                    break;
                case SelectingDialTypeOperationController.CanceledEvent _:
                    scheduler.Schedule(new CanceledEvent());
                    break;
                case SelectingDialTypeOperationController.CompletedEvent e:
                    state.SessionId = e.NewSessionId;
                    scheduler.Schedule(new CompletedEvent());
                    break;
            }
        }
}