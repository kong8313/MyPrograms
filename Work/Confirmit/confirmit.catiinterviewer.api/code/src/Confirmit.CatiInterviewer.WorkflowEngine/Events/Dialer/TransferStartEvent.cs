using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events.Dialer
{
    public class TransferStartEvent : IEventWithDescription
    {
        public string Resource { get; set; }
        public TransferType Type { get; set; }
        public TransferInitiator Initiator { get; set; }
        public string Description => $"TransferStart[Resource={Resource}, Type={Type.ToString()}, Initiator={Initiator.ToString()}]";
    }
}