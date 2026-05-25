using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Ivr;

public class IvrWaitingScheduleOperationController: BaseOperationController<IvrWaitingScheduleOperationController.State>
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class State : ConsoleOperationState
    {
    }

    public IvrWaitingScheduleOperationController() : base(OperationType.IVRWaitingSchedule)
    {
    }

    public class StartEvent : IEvent
    {
    }

    public class CompletedEvent : IEvent
    {
    }

    public static OperationStarter<State> Create()
    {
        return new OperationStarter<State>(new StartEvent());
    }

    public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
    {
        switch (evt)
        {
            case LoginIvrToDialerEvent:
            case ScheduleCallEvent:
                scheduler.Schedule(new CompletedEvent());
                break;
        }
    }
}