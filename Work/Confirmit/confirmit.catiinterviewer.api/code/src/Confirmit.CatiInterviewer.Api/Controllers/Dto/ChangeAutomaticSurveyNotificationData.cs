namespace Confirmit.CatiInterviewer.Api.Controllers.Dto
{
    public class ChangeAutomaticSurveyNotificationData : NotificationData
    {
        public int PersonId { get; set; }
        public int NewSurveyId { get; set; }
    }
}
