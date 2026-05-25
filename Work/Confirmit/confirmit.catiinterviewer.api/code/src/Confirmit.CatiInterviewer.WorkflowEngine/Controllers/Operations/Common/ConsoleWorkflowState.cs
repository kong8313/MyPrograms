namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public abstract class ConsoleWorkflowState : ConsoleOperationState
    {
        public ConsoleOperationState Operation { get; set; }
    }
}