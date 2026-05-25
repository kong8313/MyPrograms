using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto.Notifications
{
    public class ScreenPopNotificationData : NotificationData
    {
        public int DialerId { get; set; }
        public string CustomerId { get; set; }
        public long CampaignId { get; set; }
        public int PersonId { get; set; }
        public string ContactId { get; set; }
        public long CallId { get; set; }
        public DialingMode CallDialingMode { get; set; }
    }
}