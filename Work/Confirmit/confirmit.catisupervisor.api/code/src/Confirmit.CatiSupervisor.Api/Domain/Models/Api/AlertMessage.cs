using Confirmit.Notification.Sdk.V1.Model;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api
{
    public class AlertMessage
    {
        public string Message { get; set; }
        public string Subject { get; set; }
        public string Topic { get; set; }
        public MessageImportance Importance { get; set; }
    }
}
