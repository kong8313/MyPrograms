using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api
{
    public class ScheduleError
    {
        public int ScheduleId { get; set; }
        public string ProjectId { get; set; }
        public string SurveyName { get; set; }
        public int RespondentId { get; set; }
        public DateTime Timestamp { get; set; }
        public string TriggeredBy { get; set; }
        public string ExtendedStatus { get; set; }
        public string Rule { get; set; }
        public string Action { get; set; }
        public string Message { get; set; }
    }
}
