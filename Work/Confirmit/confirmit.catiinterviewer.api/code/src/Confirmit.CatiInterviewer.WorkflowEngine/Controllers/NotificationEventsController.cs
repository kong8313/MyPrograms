using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers
{
    public class NotificationEventsController : IConsoleStateController
    {
        public void Reduce(ConsoleState state, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case NotificationEvent e:
                    string eventName = e.ChildEvent.GetType().Name;

                    if (state.LastEventIds.ContainsKey(eventName) && state.LastEventIds[eventName] == e.Id)
                    {
                        // NotificationEvent is a proxy event to prevent double code execution for repeated requests
                        // Each request has the unique id (GUID). If a sender got an error it sends the request with the same id one more time
                        // If the request was already processed LastEventIds dictionary keeps its id for the specific event name
                        // So in this case we shouldn't do anything
                        return;
                    }

                    state.LastEventIds[eventName] = e.Id;
                    scheduler.Schedule(e.ChildEvent);
                    break;
            }
        }
    }
}