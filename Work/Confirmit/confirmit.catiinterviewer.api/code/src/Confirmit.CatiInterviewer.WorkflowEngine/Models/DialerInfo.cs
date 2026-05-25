using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    public class DialerInfo
    {
        public int Id { get; set; }
        public bool IsActive { get; set; }
        public DialType DialType { get; set; }
        public bool DialerOperationalStateNotification { get; set; }
    }
}
