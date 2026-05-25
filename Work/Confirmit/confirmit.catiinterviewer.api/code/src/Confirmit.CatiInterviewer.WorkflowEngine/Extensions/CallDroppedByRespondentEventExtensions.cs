using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Extensions
{
    public static class CallDroppedByRespondentEventExtensions
    {
        public static bool IsCurrentCall(this CallDroppedByRespondentEvent callDroppedEvent, ConsoleState state, int callId, long campaignId)
        {
            return callDroppedEvent.DialerId == state.Telephony.Dialer.DialerId &&
                   callDroppedEvent.CallId == callId &&
                   callDroppedEvent.CampaignId == campaignId;
        }
    }
}