using System.Collections.Generic;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class DeliveredInterviewInfo
    {
        public SurveyInfo Survey { get; set; }
        public CallInfo Call { get; set; }
        public InterviewInfo Interview { get; set; }
        public ActiveDial ActiveDial { get; set; }
        public RespondentTimezoneInfo RespondentTimezoneInfo { get; set; }
        public string InterviewUrl { get; set; }
        public LanguageInfo Language { get; set; }
        public int RecordingId { get; set; }
        public CallOutcome CallOutcome { get; set; }
        public IEnumerable<LanguageInfo> SurveyLanguages { get; set; }
        public DialConnectionState? TelephoneConnection { get; set; }

        public DeliveredInterviewInfo()
        {
        }

        public DeliveredInterviewInfo(SurveyInfo survey,
            CallInfo call,
            InterviewInfo interview,
            ActiveDial activeDial,
            RespondentTimezoneInfo respondentTimezoneInfo,
            string interviewUrl,
            LanguageInfo language,
            int recordingId,
            CallOutcome callOutcome,
            IEnumerable<LanguageInfo> surveyLanguages)
        {
            Survey = survey;
            Call = call;
            Interview = interview;
            ActiveDial = activeDial;
            RespondentTimezoneInfo = respondentTimezoneInfo;
            InterviewUrl = interviewUrl;
            Language = language;
            RecordingId = recordingId;
            CallOutcome = callOutcome;
            SurveyLanguages = surveyLanguages;
        }
    }
}
