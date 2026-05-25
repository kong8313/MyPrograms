using System;

namespace Confirmit.CatiInterviewer.Api.DAL.Models
{
    public class InterviewHistory
    {
        public int Id { get; set; }
        public int SurveyId { get; set; }
        public string TelephoneNumber { get; set; }
        public DateTime FiredTime { get; set; }
        public int? InterviewId { get; set; }
        public short? ITS { get; set; }
        public int? AppointmentID { get; set; }
        public int? WaitingTime { get; set; }
        public int? ConfirmitDuration { get; set; }
        public int? Duration { get; set; }
        public int? BatchId { get; set; }
        public int? PersonSID { get; set; }
        public byte? RoleID { get; set; }
        public int CallCenterID { get; set; }
        public int? OpenEndReviewDuration { get; set; }
        public int? LinkedInterviewSessionId { get; set; }
        public int? DisplayTime { get; set; }
        public int? PreviewTime { get; set; }
        public int? ConnectedTime { get; set; }
        public int? WrapTime { get; set; }
        public int DialType { get; set; }
	    public int? CallAttemptNumber { get; set; }
        public int? SessionId { get; set; }
        public string Custom1 { get; set; }
        public string Custom2 { get; set; }
        public string Custom3 { get; set; }
        public string Custom4 { get; set; }
        public string Custom5 { get; set; }
    }
}
