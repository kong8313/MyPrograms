using Confirmit.CatiInterviewer.WorkflowEngine.Commands;
using Confirmit.CatiInterviewer.WorkflowEngine.Commands.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers
{
    public class ConsoleController
    {
        public static IConsoleStateController[] Controllers = {
            new NotificationEventsController(),
            new DialerEventsController(),
            new ConsoleTimesController(),
            new ConsoleIntentController(),
            new ConsoleMessageController(),
            new ConsoleWorkflowController(),
            new ConsoleHistoryController(),
            new ConsolePreferencesController(),
            new ConsoleLiveMonitoringController(),
            new ConsoleConnectionStateController(),
            new ConsoleTelephonyController(),
            new ConsoleActiveCallController(),
            new ETagController(),
            new ConsoleTerminateController(),
        };

        public ConsoleState Reduce(ConsoleState state, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case LoginEvent e:
                    if (state == null)
                    {
                        state = new ConsoleState
                        {
                            Workflow = LoginOperationController.Create(e.Person).Start(scheduler),
                            Person = e.Person,
                            Domain = e.Domain,
                            JwtToken = e.JwtToken,
                            Telephony = { StationId = e.StationId },
                            Settings = e.Settings,
                            UnreadMessageCount = 0,
                        };
                    }
                    else
                    {

                        state.JwtToken = e.JwtToken;
                        state.Domain = e.Domain;
                        state.UnreadMessageCount = 0;
                        if (state.Telephony.StationId != e.StationId)
                        {
                            scheduler.Schedule(MessageFactory.CreateReloginWithAnotherStationIdWarning(state.Telephony.StationId, e.StationId));
                        }
                        else
                        {
                            scheduler.Schedule(MessageFactory.CreateMultiLoginNotification());
                        }

                    }
                    break;

                case LogoutEvent e:

                    state = null;
                    break;

                case EventCommand e when state != null:
                    var commandController = new CommandControllerProvider().Get(e.Type);

                    if (commandController.CanExecute(state) && commandController.GetEtag(state) == e.ETag && commandController.Validate(state, e.Event))
                    {
                        scheduler.Schedule(e.Event);
                        e.Result = true;
                    }

                    break;
            }

            if (state != null)
            {
                foreach (var controller in Controllers)
                    controller.Reduce(state, evt, scheduler);
            }

            return state;
        }
    }
}