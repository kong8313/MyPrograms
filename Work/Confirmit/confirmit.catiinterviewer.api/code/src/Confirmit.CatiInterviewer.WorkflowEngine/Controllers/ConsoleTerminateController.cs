using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers
{
    public class ConsoleTerminateController: IConsoleStateController
    {
        public class TerminateSessionFailed : IEvent
        {
            public Message Message { get; set; }

            public TerminateSessionFailed(Message message)
            {
                Message = message;
            }
        }

        public void Reduce(ConsoleState state, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case TerminateSessionEvent _:
                    if (!state.IsTerminateActive)
                    {
                        state.IsTerminateActive = true;
                        scheduler.Schedule("TerminateSession", TerminateSession);
                    }
                    break;
                case TerminateSessionFailed e:
                    state.IsTerminateActive = false;
                    state.Message = e.Message;
                    break;
            }
        }
        
        private async Task TerminateSession(IDispatcher dispatcher)
        {
            try
            {
                await dispatcher.PersonService.TerminateSession(dispatcher.CompanyId, dispatcher.PersonId);
            }
            catch (Exception ex)
            {
                dispatcher.Logger.LogError(ex, "Error during user initiated session termination");
                await dispatcher.RaiseEventAsync(new TerminateSessionFailed(MessageFactory.CreateTerminateSessionFailedError()));
            }
        }
    }
}