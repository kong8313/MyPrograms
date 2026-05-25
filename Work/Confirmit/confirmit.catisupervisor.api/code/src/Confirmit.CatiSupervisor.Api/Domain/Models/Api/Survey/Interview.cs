using System;
using Confirmit.CatiSupervisor.Api.Common.Enums;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey
{
    public enum ReviewStatus : byte
    {
        NotSentToReview,
        SentToReview,
        ReviewStarted,
        ReviewCompleted
    }
    
    public enum InterviewDialingMode
    {
        /// <summary>
        /// Use dialing mode specified for survey
        /// </summary>
        Default = 0,
        
        /// <summary>
        /// Dial to respondent during an interview
        /// </summary>
        Preview = 2,

        /// <summary>
        /// Additional interview dialing mode to separate dialing to cell phones
        /// </summary>
        SpecialDial = 5
    };
    
    public class Interview
    {
        public int Id { get; set; }
        public string TelephoneNumber { get; set; }
        public string RespondentName { get; set; }
        public int? TimezoneId { get; set; }
        public int ExtendedStatus { get; set; }
        public DateTime? LastCallTime { get; set; }
        public int? LastCallInterviewerId { get; set; }
        public InterviewDialingMode DialingMode { get; set; }
        public bool IsSentToReview { get; set; }
        public DialType DialType { get; set; }
        public ReviewStatus ReviewStatus { get; set; }
        public Call Call { get; set; }
        public DateTime? AppointmentTimeLocal { get; set; }
        public DateTime? AppointmentTimeUtc { get; set; }
    }
}