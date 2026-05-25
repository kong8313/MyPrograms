using System;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto
{
    public class NewAppointmentData
    {
        public DateTime AppointmentDateTime { get; set; }
        public DateTime? ExpirationDateTime { get; set; }
        public int? TimeZoneId { get; set; }
        public int TimezoneDifference { get; set; }
    }

    public class AppointmentData : NewAppointmentData
    {
        public int Id { get; set; }
        public string ProjectId { get; set; }
        public string ProjectName { get; set; }
        public int InterviewId { get; set; }
        public int State { get; set; }
        public bool OutsideShift { get; set; }
        public DateTime? AppointmentDateTimeForRespondent { get; set; }
        public string TimezoneDisplayName { get; set; }
    }
}
