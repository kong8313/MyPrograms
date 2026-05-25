using System;
using System.Collections.Generic;
using System.Text;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Telephony;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows
{
    public class LogoutWorkflowController : BaseWorkflowController<LogoutWorkflowController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleWorkflowState
        {
        }

        public class StartEvent : IEvent {}

        public static OperationStarter<State> Create()
        {
            return new OperationStarter<State>(new StartEvent());
        }

        public LogoutWorkflowController() : base(OperationType.LogoutWorkflow)
        {
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent _:
                    if (state.Telephony.Dialer != null)
                        operation.Operation = LogoutFromDialerOperationController.Create().Start(scheduler);
                    else
                        operation.Operation = LogoutOperationController.Create().Start(scheduler);
                    break;
                case LogoutFromDialerOperationController.CompletedEvent _:
                    operation.Operation = LogoutOperationController.Create().Start(scheduler);
                    break;
            }
        }

    }
}
