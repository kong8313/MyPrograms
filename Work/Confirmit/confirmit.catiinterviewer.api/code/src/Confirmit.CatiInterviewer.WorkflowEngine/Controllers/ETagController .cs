using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers
{
    public class ETagController: IConsoleStateController
    {
        public void Reduce(ConsoleState state, IEvent evt, IScheduler scheduler)
        {
            state.ETag++;
        }
    }
}