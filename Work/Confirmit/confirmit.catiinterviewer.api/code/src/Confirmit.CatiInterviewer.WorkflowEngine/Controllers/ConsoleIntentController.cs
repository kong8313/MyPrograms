using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.ConfigureTaskChoice;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Extensions;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers
{
    public class ConsoleIntentController : IConsoleStateController
    {
        public void Reduce(ConsoleState state, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case UpdateBreakIntentEvent breakEvent when state != null:
                    {
                        state.Intents.BreakTypeId = breakEvent.BreakTypeId;
                        state.Intents.Logout = false;
                        break;
                    }
                case UpdateTaskChoiceIntentEvent updateTaskChoiceIntent when state != null:
                    {
                        state.Intents.SelectTaskChoice = updateTaskChoiceIntent.UpdateTaskChoiceIntent;
                        state.Intents.Logout = false;
                        state.Intents.BreakTypeId = null;
                        break;
                    }
                case UpdateLogoutIntentEvent setLogoutEvent when state != null:
                    {
                        state.Intents.Logout = setLogoutEvent.LogoutIntent;
                        state.Intents.BreakTypeId = null;
                        state.Intents.SelectTaskChoice = false;
                        break;
                    }
                //If at least one ConfigureTaskChoiceWorkflowController completed, we can be sure that ChangeAutomaticSurveySeamless intent no longer needed
                case ConfigureTaskChoiceWorkflowController.CompletedEvent _:
                    {
                        state.Intents.SelectTaskChoice = false;
                        if (state.Intents.ChangeAutomaticSurveySeamless)
                        {
                            state.Intents.ChangeAutomaticSurveySeamless = false;
                            if (state.TaskChoice.TaskChoice == TaskChoiceMode.SurveyAssignment && state.TaskChoice.Survey.Id == state.Person.AutomaticSurveyId)
                            {
                                scheduler.Schedule(MessageFactory.CreateSurveySwitchNotification(state.TaskChoice.Survey.Name, state.TaskChoice.Survey.ProjectId));
                            }
                        }
                        break;
                    }
                case ChangeAutomaticSurveyIntentEvent e:
                    {
                        state.Intents.ChangeAutomaticSurveySeamless = true;
                        state.Person.AutomaticSurveyId = e.NewSurveyId;
                        break;
                    }
                case ConfirmEvent e when e.Option == ConfirmOption.Logout:
                    {
                        state.Intents.Logout = true;
                        state.Intents.BreakTypeId = null;
                        state.Intents.SelectTaskChoice = false;
                        break;
                    }
                case SelectingTaskChoiceOperationController.CompletedEvent _:
                    state.Intents.SelectTaskChoice = false;
                    break;
            }
        }
    }
}