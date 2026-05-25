using Confirmit.Notification.Sdk.V1.Model;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.SupervisorAlerts
{
    public class SupervisorAlert
    {
        public string MarkdownMessage { get; set; }
        public string Subject { get; set; }
        public MessageImportance Importance { get; set; }
        public string Topic { get; set; }
        public string AlertType { get; set; }
        public int CallCenterId { get; set; }
    }
}
