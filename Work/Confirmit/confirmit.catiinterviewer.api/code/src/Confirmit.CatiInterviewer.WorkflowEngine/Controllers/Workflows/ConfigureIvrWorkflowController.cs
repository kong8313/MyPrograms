using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Ivr;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows;

public enum IvrLastFailedWorkflowType
{
    ConfigureTaskChoice,
    InterviewDelivery
}

public class ConfigureIvrWorkflowController: BaseWorkflowController<ConfigureIvrWorkflowController.State>
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class State : ConsoleWorkflowState
    {
        public IvrLastFailedWorkflowType IvrLastFailedWorkflowType { get; set; }
    }

    public class StartEvent : IEvent
    {
        public IvrLastFailedWorkflowType IvrLastFailedWorkflowType { get; set; }
    }

    public static OperationStarter<State> Create(IvrLastFailedWorkflowType ivrLastFailedWorkflowType)
    {
        return new OperationStarter<State>(new StartEvent() {IvrLastFailedWorkflowType = ivrLastFailedWorkflowType});
    }

    public ConfigureIvrWorkflowController() : base(Common.OperationType.ConfigureIVRWorkflow)
    {
    }

    public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
    {
        switch (evt)
        {
            case StartEvent e:
                operation.IvrLastFailedWorkflowType = e.IvrLastFailedWorkflowType;
                // Used after ivr agent tried to get interview or configure Task Choice, but failed, so we should wait next schedule request to not spam the server
                operation.Operation = IvrWaitingScheduleOperationController.Create().Start(scheduler);
                break;
            case IvrWaitingScheduleOperationController.CompletedEvent:
                if (operation.IvrLastFailedWorkflowType == IvrLastFailedWorkflowType.ConfigureTaskChoice)
                {
                    state.Workflow = ConfigureTaskChoiceWorkflowController.Create().Start(scheduler);
                }
                else
                {
                    state.Workflow = InterviewDeliveryWorkflowController.Create().Start(scheduler);
                }
                break;
        }
    }
}