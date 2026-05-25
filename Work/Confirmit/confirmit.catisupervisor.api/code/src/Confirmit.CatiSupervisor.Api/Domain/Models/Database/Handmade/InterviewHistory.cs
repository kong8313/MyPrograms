using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade
{
    public class InterviewHistory
    {
        public int? ID { get; set; }
        public int? SurveyID { get; set; }
        public DateTime? EndTime { get; set; }
        public int? InterviewID { get; set; }
        public int? ITS_ID { get; set; }
        public string TransientState { get; set; }
        public int? WaitingTime { get; set; }
        public int? Duration { get; set; }
        public string Role { get; set; }
        public string Person { get; set; }
        public int? AppointmentID { get; set; }
        public string ContactName { get; set; }
        public DateTime? TimeToCall { get; set; }
        public DateTime? TimeToExpire { get; set; }
        public string TelephoneNumber { get; set; }
        public string RespondentName { get; set; }
        public int? TimeZoneID { get; set; }
        public string TimeZone { get; set; }
        public int? LinkedInterviewSessionId { get; set; }
        public string CallCenterName { get; set; }
    }
}
