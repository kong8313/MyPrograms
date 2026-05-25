using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    public class InterviewStatus
    {
        public int Code { get; set; }
        public string Name { get; set; }

        public static InterviewStatus FromCallOutcome(CallOutcome outcome)
        {
            return new InterviewStatus() { Code = (int)outcome, Name = outcome.ToString() };
        }

        public static InterviewStatus FromExtendedStatusInfo(ExtendedStatusInfo info)
        {
            return info == null ? null : new InterviewStatus() { Code = info.StateId, Name = info.Name };
        }
    }
}
