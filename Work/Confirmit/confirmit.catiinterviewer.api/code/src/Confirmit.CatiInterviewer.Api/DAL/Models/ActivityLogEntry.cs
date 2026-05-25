using System;

namespace Confirmit.CatiInterviewer.Api.DAL.Models
{
    public class ActivityLogEntry
    {
        public int EventTypeId { get; set; }
        public string EventTypeName { get; set; }
        public string ServerName { get; set; }
        public int CompanyId { get; set; }
        public int? SurveyId { get; set; }
        public string ProjectId { get; set; }
        public int InterviewerSid { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime FinishTime { get; set; }
        public int Duration { get; set; }
        public string PhoneNumber { get; set; }
        public string Details { get; set; }
        public int? InterviewId { get; set; }
    }
}
