using System;
using System.Collections.Generic;
using System.Linq;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.ConfigureTaskChoice;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Common
{
    public interface IOperationStateController
    {
        OperationType Type { get; }
        Type StateType { get; }

        void Reduce(ConsoleState state, ConsoleOperationState operation, IEvent evt, IScheduler scheduler);
    }

    public static class OperationStateControllerExtensions
    {
        public static IOperationStateController Get(
            this IEnumerable<IOperationStateController> controllers, OperationType operationType)
        {
            return controllers.Single(x => x.Type == operationType);
        }

        public static OperationType GetOperationType(this IEnumerable<IOperationStateController> controllers, Type type)
        {
            return controllers.Single(x => x.StateType == type).Type;
        }
    }

}