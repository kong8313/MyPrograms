using System;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    public class CompleteInterviewData
    {
        public int Its { get; set; }
        public CompleteInterviewOperationType OperationType { get; set; }
        public DateTime InterviewStartTime { get; set; }
        public SurveyInfo Survey { get; set; }
        public InterviewInfo Interview { get; set; }
        public AppointmentInfo Appointment { get; set; }
        public int? LinkedInterviewSessionId { get; set; }
        public int? CallAttemptNumber { get; set; }
        public CallInfo Call { get; set; }
        public string InterviewUrl { get; set; }
        public LanguageInfo Language { get; set; }
        public int RecordingId { get; set; }
        public CallOutcome CallOutcome { get; set; }
        public DialConnectionState? TelephoneConnection { get; set; }
    }
}
