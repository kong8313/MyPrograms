using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.LookupInterview;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers
{
    public class ConsoleActiveCallController : IConsoleStateController
    {
        public void Reduce(ConsoleState state, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case CompleteInterviewOperationController.CompletedEvent _:
                    state.ActiveCall = null;
                    break;
                case InterviewLookupOperationController.CompletedEvent e:
                    state.ActiveCall = e.Data?.Call;
                    break;
                case PredictiveLookupInterviewOperationController.CompletedEvent e:
                    state.ActiveCall = e.Data?.Call;
                    break;
                case StartLinkedInterviewOperationController.CompletedEvent e:
                    state.ActiveCall = e.Data?.Call;
                    break;
            }
        }
    }
}
