using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using System;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers
{
    class ConsoleMessageController : IConsoleStateController
    {
        public void Reduce(ConsoleState state, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case IUserMessageEvent e:
                    state.Message = e.Message;
                    break;
                case ClearMessageStateEvent _:
                    state.Message = null;
                    break;
                case LoginEvent e when e.Person.ImproperLogout:
                    scheduler.Schedule("ClearImproperLogoutFlag", ClearImproperLogoutFlag);
                    scheduler.Schedule(MessageFactory.CreateImproperLogoutWarning());
                    break;
                case NewMessageEvent e:
                    if (state.Settings.EnableMessaging)
                    {
                        state.SupervisorMessage = new SupervisorMessage()
                        {
                            Message = e.Message,
                            SupervisorName = e.SupervisorName,
                            Id = Guid.NewGuid(),
                        };
                        state.UnreadMessageCount++;
                    }
                    break;
                case ClearSupervisorMessageEvent _:
                    state.SupervisorMessage = null;
                    break;
                case UpdateUnreadMessageCountEvent _:
                case LoginEvent _:
                    if (state.Settings.EnableMessaging)
                    {
                        scheduler.Schedule("SetPersonUnreadMessageCount", SetPersonUnreadMessageCount, state.Settings.EnableTwoWayMessaging);
                    }
                    break;
                case SetUnreadMessageCountEvent e:
                    if (state.Settings.EnableMessaging)
                    {
                        state.UnreadMessageCount = e.UnreadMessageCount;
                    }
                    break;
            }
        }

        private async Task ClearImproperLogoutFlag(IDispatcher dispatcher)
        {
            await dispatcher.PersonService.ClearImproperLogoutFlag(dispatcher.CompanyId, dispatcher.PersonId);
        }

        private async Task SetPersonUnreadMessageCount(IDispatcher dispatcher, bool isTwoWayMessagingEnabled)
        {
            var notReadMessages = await dispatcher.PersonService.GetPersonsUnreadMessagesCount(dispatcher.CompanyId, dispatcher.PersonId, isTwoWayMessagingEnabled);

            await dispatcher.RaiseEventAsync(new SetUnreadMessageCountEvent() { UnreadMessageCount = notReadMessages });
        }
    }
}
