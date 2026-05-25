namespace Confirmit.CatiInterviewer.Api.Controllers.Dto
{
    public class UpdateLiveMonitoringStateNotificationData : NotificationData
    {
        public bool LiveMonitoringStarted { get; set; }
        public int PersonId { get; set; }
    }
}
