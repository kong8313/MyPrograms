using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers
{
    public class ConsoleConnectionStateController : IConsoleStateController
    {
        public void Reduce(ConsoleState state, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case UpdateConnectionStateEvent e:
                    {
                        if (e.Connected)
                        {
                            state.ConnectionState.ConnectionId = e.ConnectionId;
                            state.ConnectionState.Connected = true;
                            state.ConnectionState.LastDisconnectedTime = null;
                            state.ConnectionState.MessageBrokerRoutingKey = e.MessageBrokerRoutingKey;
                        }
                        else if (e.ConnectionId == state.ConnectionState.ConnectionId)
                        {
                            state.ConnectionState.ConnectionId = null;
                            state.ConnectionState.Connected = false;
                            state.ConnectionState.LastDisconnectedTime = scheduler.GetUtcNow();
                            state.ConnectionState.MessageBrokerRoutingKey = null;
                        }

                        break;
                    }
            }
        }
    }
}