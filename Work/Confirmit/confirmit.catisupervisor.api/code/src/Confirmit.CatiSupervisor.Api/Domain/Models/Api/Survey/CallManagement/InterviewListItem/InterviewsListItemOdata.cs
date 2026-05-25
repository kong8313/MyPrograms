using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement
{
    public class InterviewsListItemOdata
    {
        public int? CallId { get; set; }
        public string SurveyId { get; set; }
        [Key]
        public int InterviewId { get; set; }
        public string TelephoneNumber { get; set; }
        public string RespondentName { get; set; }
        public int DialingMode { get; set; }
        public string DialTypeName { get; set; }
        public int DialTypeId { get; set; }
        public DateTime? TimeToCall { get; set; }
        public DateTime? ExpireTime { get; set; }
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
        public DateTime? TimeOfLastCall { get; set; }
        public DateTime? AppointmentTime { get; set; }
        public DateTime? AppointmentExpiration { get; set; }
        /// <summary>
        /// See <see cref="Confirmit.NetCore.Cati.Framework.Common.CallState"/> for possible values.
        /// </summary>
        public int? CallState { get; set; }
        /// <summary>
        /// See <see cref="Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.ReviewStatus"/> for possible values.
        /// </summary>
        public int ReviewStatus { get; set; }
        public Dictionary<string, object> ConfirmitVariables { get; set; }
    }
}
