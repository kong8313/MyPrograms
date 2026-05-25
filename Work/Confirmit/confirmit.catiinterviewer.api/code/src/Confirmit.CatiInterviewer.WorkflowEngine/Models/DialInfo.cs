namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    /// <remarks>
    /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
    /// Only add new fields, not rename or delete existing. 
    /// </remarks>
    public class DialInfo
    {
        public string PhoneNumber { get; set; }
        public string DialingText { get; set; }
        public CallInfo Call { get; set; }
        public SurveyInfo Survey { get; set; }
        public InterviewInfo Interview { get; set; }
    }
}