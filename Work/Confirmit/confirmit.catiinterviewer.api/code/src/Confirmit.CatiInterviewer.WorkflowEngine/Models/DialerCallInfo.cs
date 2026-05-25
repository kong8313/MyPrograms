using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Models
{
    public class DialerCallInfo
    {
        public int interviewId { get; set; }
        public long callId { get; set; }
        public bool isRecording { get; set; }
        public int agentId { get; set; }
        public DialingMode diallingMode { get; set; }
    }
}
