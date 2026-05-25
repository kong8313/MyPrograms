using System;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api
{
    public class InterviewerActivityData
    {
        public int SurveyId { get; set; }
        public string ProjectId { get; set; }
        public string ProjectName { get; set; }
        public int InterviewId { get; set; }
        public int PersonId { get; set; }
        public DateTime? TimeCallDelivered { get; set; }
        public string State { get; set; }
        public DateTime? TimeStateChanged { get; set; }
        public int TimezoneId { get; set; }
        public int DialingMode { get; set; }
        public int CallOutcome { get; set; }
        public byte InterviewState { get; set; }
        public byte StatusLogout { get; set; }
        public byte LoggedInToDialerState { get; set; }
        public bool IsPredictive { get; set; }
        public int? CallId { get; set; }
        public DateTime? LastKeepAliveTime { get; set; }
        public int ProblemId { get; set; }
        public DateTime? LockTime { get; set; }
        public string StationId { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime StartSessionTime { get; set; }
        public int DialerId { get; set; }
        public string StationExtensionNumber { get; set; }
        public int CallCenterId { get; set; }
        public int SessionId { get; set; }
        public int NewSurveyId { get; set; }
        public byte DialTypeId { get; set; }
        public DateTime? OpenEndReviewStartTime { get; set; }
        public byte CallType { get; set; }
        public int? LinkedCallId { get; set; }
        public int? SelectedSurveyId { get; set; }
        public byte CallConnectionState { get; set; }
        public int? BreakTypeId { get; set; }
        public bool IsWebConsole { get; set; }
        public string JsonContext { get; set; }
        public TaskContext Context { get; set; }
    }
}
