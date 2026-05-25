using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers
{
    public class DialerEventsController : IConsoleStateController
    {
        public void Reduce(ConsoleState state, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case CallOutcomeEvent e:
                    state.Telephony.LastDialerCallOutcomeEvent = e;
                    break;
                case ScreenPopEvent e:
                    state.Telephony.LastDialerScreenPopEvent = e;
                    break;
                case AgentStateEvent e:
                    state.Telephony.IsAgentAvailableForInterviewing = e.AgentState == AgentState.READY;
                    break;
            }
        }
    }
}
