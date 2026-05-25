using System;

namespace Confirmit.CatiInterviewer.Api.DAL.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        public int InterviewId { get; set; }
        public DateTime Time { get; set; }
        public DateTime? ExpTime { get; set; }
        public int State { get; set; }
        public string ContactName { get; set; }
        public string RespondentName { get; set; }
        public int? TimeZoneId { get; set; }
    }
}
