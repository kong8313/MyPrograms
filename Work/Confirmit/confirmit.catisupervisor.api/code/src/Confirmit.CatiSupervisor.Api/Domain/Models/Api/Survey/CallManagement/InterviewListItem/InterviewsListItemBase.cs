using Confirmit.NetCore.Cati.Framework.Common;
using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement
{
    public class InterviewsListItemBase
    {
        public int? CallId { get; set; }
        public string SurveyId { get; set; }
        public int InterviewId { get; set; }
        public string TelephoneNumber { get; set; }
        public string RespondentName { get; set; }
        public DialingMode DialingMode { get; set; }
        public string DialTypeName { get; set; }
        public int DialTypeId { get; set; }
        public DateTimeOffset? TimeToCall { get; set; }
        public DateTimeOffset? ExpireTime { get; set; }
        public int? Priority { get; set; }
        public string LastInterviewerName { get; set; }
        public int? LastInterviewerId { get; set; }
        public string ExtendedStatusName { get; set; }
        public int ExtendedStatusId { get; set; }
        public string AssignedResourceName { get; set; }
        public int? AssignedResourceId { get; set; }
        public string TimezoneName { get; set; }
        public int? TimezoneId { get; set; }
        public int CallAttemptsCount { get; set; }
        public string ShiftType { get; set; }
        public int? ShiftTypeId { get; set; }
        public DateTimeOffset? TimeOfLastCall { get; set; }
        public DateTimeOffset? AppointmentTime { get; set; }
        public DateTimeOffset? AppointmentExpiration { get; set; }
        public CallState? CallState { get; set; }
        public ReviewStatus ReviewStatus { get; set; }
    }
}
