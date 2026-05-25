using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer;

public class IvrTransferStartedEvent : IEventWithDescription
{
    public IvrSubmitEvent IvrSubmitEvent { get; set; }

    public string Description => $"TransferStarted[IvrSubmitEvent={IvrSubmitEvent.Description}]";
}