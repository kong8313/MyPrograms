using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto.Notifications;

public class CustomIvrInterviewEndNotificationData : NotificationData
{
    public int DialerId { get; set; }
    public long CampaignId { get; set; }
    public int PersonId { get; set; }
    public int InterviewId { get; set; }
    public long CallId { get; set; }
    public CallOutcome CallOutcome { get; set; }
}