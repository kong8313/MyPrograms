using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    public class LookupInterviewSettings
    {
        public int SurveyId { get; set; }
        public int InterviewId { get; set; }
        public TaskChoiceMode TaskChoice { get; set; }
        public bool QuotaClusteringEnabled { get; set; }
    }
}
