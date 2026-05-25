using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Events
{
    public class TransferFinishEvent : IEventWithDescription
    {
        public int SurveyId { get; set; }
        public int InterviewId { get; set; }
        public string TransferId { get; set; }
        public string Description => $"TransferFinish[TransferId={TransferId}]";
    }
}