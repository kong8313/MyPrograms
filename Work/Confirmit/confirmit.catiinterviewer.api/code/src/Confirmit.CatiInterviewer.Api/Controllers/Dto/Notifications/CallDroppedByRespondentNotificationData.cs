namespace Confirmit.CatiInterviewer.Api.Controllers.Dto.Notifications
{
    public class CallDroppedByRespondentNotificationData : NotificationData
    {
        public int DialerId { get; set; }
        public long CampaignId { get; set; }
        public int PersonId { get; set; }
        public long CallId { get; set; }
    }
}