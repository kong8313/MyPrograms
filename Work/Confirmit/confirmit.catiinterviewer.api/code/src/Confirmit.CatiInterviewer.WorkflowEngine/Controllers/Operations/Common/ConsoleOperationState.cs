using System;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common
{
    /// <summary>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </summary>
    public abstract class ConsoleOperationState
    {
        public ConsoleOperationState()
        {
            Type = ConsoleWorkflowController.Controllers.GetOperationType(GetType());
            UpdateOperationStartTime();
        }

        public OperationType Type { get; set; }

        public DateTime OperationStartTime { get; set; }

        public override string ToString()
        {
            return $"Type={Type}";
        }

        public void UpdateOperationStartTime()
        {
            OperationStartTime = DateTime.UtcNow;
        }
    }
}