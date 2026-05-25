using System;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class AppointmentInfo
    {
        public int Id { get; set; }
        public DateTime AppointmentDateTime { get; set; }
        public DateTime? ExpirationDateTime { get; set; }
        public string ProjectId { get; set; }
        public int InterviewId { get; set; }
        public bool OutsideShift { get; set; }
        public int? TimeZoneId { get; set; }
        public int TimezoneDifference { get; set; }
        public string TimezoneDisplayName { get; set; }
    }
}
