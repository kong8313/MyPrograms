using System;

namespace Confirmit.CatiInterviewer.Api.DAL.Models
{
    public class BvSpGetAllAppointmentsForUserEntity
    {
        public int? ID { get; set; }
        public int? InterviewSID { get; set; }
        public string ContactName { get; set; }
        public DateTime? Time { get; set; }
        public DateTime? ExpTime { get; set; }
        public string ProjectID { get; set; }
        public string projectName { get; set; }
        public int? TZID { get; set; }
    }
}
