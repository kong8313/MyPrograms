using System;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.DAL.Models
{
    public class DbTask
    {
        public int SurveySID { get; set; }
        public int InterviewID { get; set; }
        public int PersonSID { get; set; }
        public DateTime? TimeCallDelivered { get; set; }
        public string State { get; set; }
        public DateTime? TimeStateChanged {get;set;}
        public int TzID { get; set; }
        public int DiallingMode { get; set; }
        public int CallOutcome { get; set; }
        public byte InterviewState { get; set; }
        public byte StatusLogout { get; set; }
        public byte LoggedInToDialerState { get; set; }
        public bool IsLoginRCToDialer { get; set; }
        public int? CallID { get; set; }
        public DateTime? LastKeepAliveTime { get; set; }
        public int ProblemId { get; set; }
        public DateTime? LockTime { get; set; }
        public string StationId { get; set; } = "";
        public DateTime? StartTime { get; set; }
        public Guid? AuthenticationKey { get; set; }
        public DateTime StartSessionTime { get; set; }
        public byte[] EncryptionKey { get; set; } = new byte[] { };
        public byte[] EncryptionIV { get; set; } = new byte[] { };
        public int DialerId { get; set; }
        public string StationExtensionNumber { get; set; } = "";
        public bool IsDialerAgentLocal { get; set; }
        public int CallCenterID { get; set; }
        public int SessionId { get; set; }
        public int NewSurveySID { get; set; }
        public byte DialTypeId { get; set; }
        public DateTime? OpenEndReviewStartTime { get; set; }
        public DateTime CurrentUtcTime { get; set; }
        public byte CallType { get; set; }
        public int? LinkedCallId { get; set; }
        public string LinkedChain { get; set; }
        public int? LinkedInterviewSessionId { get; set; }
        public int? SelectedSurveyId { get; set; }
        public string JsonContext { get; set; }
        public byte CallConnectionState { get; set; }
        public int? BreakTypeId { get; set; }
        public bool IsWebConsole { get; set; }
        public string JsonWebConsoleState { get; set; }
    }
}
