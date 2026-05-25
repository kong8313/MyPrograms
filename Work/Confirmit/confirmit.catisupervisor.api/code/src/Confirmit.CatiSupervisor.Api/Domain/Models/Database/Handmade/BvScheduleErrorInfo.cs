using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade
{
    public class BvScheduleErrorInfo
    {
        public int Id { get; set; }
        public int ScheduleId { get; set; }
        public string ProjectId { get; set; }
        public string SurveyName { get; set; }
        public int InterviewId { get; set; }
        public DateTime Timestamp { get; set; }
        public string TriggeredBy { get; set; }
        public string ExtendedStatus { get; set; }
        public string RuleNumber { get; set; }
        public string Action { get; set; }
        public string Message { get; set; }
    }
}
