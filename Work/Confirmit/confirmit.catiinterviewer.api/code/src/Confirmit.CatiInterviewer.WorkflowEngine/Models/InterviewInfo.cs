using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class InterviewInfo
    {
        public int SurveyId { get; set; }
        public int InterviewId { get; set; }
        public string SID { get; set; }
        public string RespondentName { get; set; }
        public string PhoneNumber { get; set; }
        public int TimezoneId { get; set; }
        public string ExtensionNumber { get; set; }
        public DialingMode DialingMode { get; set; }
        public CallOutcome TransientState { get; set; }
    }
}
