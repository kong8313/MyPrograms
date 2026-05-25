using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.State
{
    public static class ConsoleStateExtensions
    {
        public static bool HasActive(this ConsoleIntentsState intents)
        {
            return intents.Logout || intents.BreakTypeId != null || intents.SelectTaskChoice || intents.ChangeAutomaticSurveySeamless;
        }

        public static ConsoleOperationState ActiveOperation(this ConsoleState state)
        {
            var operation = state.Workflow;
            while (operation is ConsoleWorkflowState workflow)
            {
                operation = workflow.Operation;
            }

            return operation;
        }
        
        public static T ActiveOperation<T>(this ConsoleState state)
        {
            var operation = state.Workflow;
            while (operation is ConsoleWorkflowState workflow)
            {
                if (workflow is T workflowState)
                {
                    return workflowState;
                }
                operation = workflow.Operation;
            }

            if (operation is T operationState)
            {
                return operationState;
            }
            
            return default;
        }
    }
}
