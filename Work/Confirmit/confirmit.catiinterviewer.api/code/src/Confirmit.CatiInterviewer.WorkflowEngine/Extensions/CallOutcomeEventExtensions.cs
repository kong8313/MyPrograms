using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Extensions
{
    public static class CallOutcomeEventExtensions
    {
        public static bool IsCurrentCall(this CallOutcomeEvent outcomeEvent, ConsoleState state, DialInfo info)
        {
            return outcomeEvent.DialerId == state.Telephony.Dialer.DialerId &&
                   outcomeEvent.CallId == info.Call.Id &&
                   outcomeEvent.CampaignId == info.Survey.CampaignId;
        }
    }
}