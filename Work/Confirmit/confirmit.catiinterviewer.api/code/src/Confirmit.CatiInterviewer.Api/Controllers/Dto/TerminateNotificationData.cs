namespace Confirmit.CatiInterviewer.Api.Controllers.Dto
{
    public class TerminateNotificationData : NotificationData
    {
        public int PersonId { get; set; }
        public long? MonitoringSessionId { get; set; }
    }
}