using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class ChangeDialAttachmentEvent: IEventWithDescription
    {
        public ActiveDial ActiveDial { get; set; }
        public string Description => $"UpdateTelephonyState[{ActiveDial?.State.ToString() ?? "Disconnected"}]";
    }
}
