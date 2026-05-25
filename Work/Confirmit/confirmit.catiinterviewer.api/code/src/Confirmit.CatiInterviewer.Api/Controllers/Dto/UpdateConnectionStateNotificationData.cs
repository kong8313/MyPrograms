namespace Confirmit.CatiInterviewer.Api.Controllers.Dto
{
    public class UpdateConnectionStateNotificationData
    {
        public int CompanyId { get; set; }
        public int PersonId { get; set; }
        public string ConnectionId { get; set; }
        public bool Connected { get; set; }
        public string MessageBrokerRoutingKey { get; set; }
    }
}