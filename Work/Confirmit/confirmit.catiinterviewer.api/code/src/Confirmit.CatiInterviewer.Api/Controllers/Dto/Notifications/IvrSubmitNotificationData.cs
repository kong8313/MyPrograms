using System.Collections.Generic;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto.Notifications;

public class IvrSubmitNotificationData : NotificationData
{
    public int DialerId { get; set; }
    public long CampaignId { get; set; }
    public int PersonId { get; set; }
    public KeyValuePair<string, string>[] Variables { get; set; }
}