using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.ConfigureDialType;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.ConfigureTaskChoice;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Interviewing;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Ivr;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.LookupInterview;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Telephony;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers
{
    public class ConsoleWorkflowController : IConsoleStateController
    {
        public static IOperationStateController[] Controllers =
        {
            new SelectingTaskChoiceOperationController(),
            new SelectingDialTypeOperationController(),
            new SelectingSurveyOperationController(),
            new ApplyingTaskChoiceSettingsOperationController(),
            new LoginOperationController(),
            new SelectingInterviewOperationController(),
            new InterviewLookupOperationController(),
            new InterviewDeliveryOperationController(),
            new NoCallsOperationController(),
            new InterviewingOperationController(),
            new LogoutOperationController(),
            new BreakOperationController(),
            new ConfirmOperationController(),
            new ErrorOperationController(),
            new DetectTelephonyConfigurationOperationController(),
            new EditTelephonyConfigurationOperationController(),
            new IvrWaitingScheduleOperationController(),
            new LoginToDialerOperationController(),
            new ChangeSurveyOnDialerOperationController(),
            new LogoutFromDialerOperationController(),
            new ConfigureTelephonyWorkflowController(),
            new ConfigureTaskChoiceWorkflowController(),
            new ConfigureDialTypeWorkflowController(),
            new InterviewDeliveryWorkflowController(),
            new InterviewLookupWorkflowController(),
            new InterviewingWorkflowController(),
            new SetupTelephonyWorkflowController(),
            new LogoutWorkflowController(),
            new ConfigureIvrWorkflowController(),
            new PredictiveLookupInterviewOperationController(),
            new CompleteInterviewOperationController(),
            new DialOperationController(),
            new RedialOperationController(),
            new ResultOperationController(),
            new StartLinkedInterviewOperationController(),
            new OutgoingTransferOperationController(),
            new IncomingTransferOperationController(),
            new LoginSoftphoneAgentOperationController(),
        };

        public void Reduce(ConsoleState state, IEvent evt, IScheduler scheduler)
        {
            Controllers.Get(state.Workflow.Type).Reduce(state, state.Workflow, evt, scheduler);

            switch (evt)
            {
                case LoginOperationController.CompletedEvent e:
                    if (state.Settings.ManualDialTypeSelection && !state.Person.IsIvrAgent())
                    {
                        state.Workflow = ConfigureDialTypeWorkflowController.Create().Start(scheduler);
                    }
                    else
                    {
                        state.Workflow = ConfigureTaskChoiceWorkflowController.Create().Start(scheduler);
                    }
                    break;
                case ConfigureDialTypeWorkflowController.CompletedEvent:
                    state.Workflow = ConfigureTaskChoiceWorkflowController.Create().Start(scheduler);
                    break;
                case ConfigureDialTypeWorkflowController.CanceledEvent:
                    if (!HandlingIntents(state, scheduler))
                    {
                        state.Workflow = ConfigureDialTypeWorkflowController.Create().Start(scheduler);
                    }
                    break;
                case ConfigureTaskChoiceWorkflowController.ReturnedEvent:
                    state.Workflow = ConfigureDialTypeWorkflowController.Create().Start(scheduler);
                    break;
                case ConfigureTaskChoiceWorkflowController.CanceledEvent:
                    if (!HandlingIvrWorkflowEvent(state, scheduler, IvrLastFailedWorkflowType.ConfigureTaskChoice) && !HandlingIntents(state, scheduler))
                    {
                        state.Workflow = ConfigureTaskChoiceWorkflowController.Create().Start(scheduler);
                    }
                    break;
                case InterviewDeliveryWorkflowController.CompletedEvent e:
                    state.Workflow = InterviewingWorkflowController.Create(e.Data).Start(scheduler);
                    break;
                case InterviewingWorkflowController.FailedEvent e:
                    if (state.Person.IsIvrAgent())
                    {
                        StartNextOperation(state, scheduler);
                    }
                    else
                    {
                        var errorMessage = MessageFactory.CreateTelephonyProblemError(e.TelephonyError, state.Telephony.StationId);
                        state.Workflow = ErrorOperationController.Create(Incidents.WorkingWithTelephony, errorMessage).Start(scheduler);
                    }
                    break;
                case InterviewDeliveryWorkflowController.CanceledEvent _:
                    if (!HandlingIvrWorkflowEvent(state, scheduler, IvrLastFailedWorkflowType.InterviewDelivery) && !HandlingIntents(state, scheduler))
                    {
                        StartNextOperation(state, scheduler);
                    }
                    break;
                case ConfigureTaskChoiceWorkflowController.CompletedEvent _:
                    if (!HandlingIntents(state, scheduler))
                    {
                        StartNextOperation(state, scheduler);
                    }
                    break;

                case InterviewingWorkflowController.CompletedEvent e:
                    if (!HandlingIntents(state, scheduler, e.Data.Interview.SurveyId))
                    {
                        StartNextOperation(state, scheduler);
                    }
                    break;
                case BreakOperationController.CompletedEvent _:
                    if (!HandlingIntents(state, scheduler))
                    {
                        if (state.TaskChoice != null && (state.TaskChoice.TaskChoice != TaskChoiceMode.SurveyAssignment || state.TaskChoice.Survey != null))
                            state.Workflow = InterviewDeliveryWorkflowController.Create().Start(scheduler);
                        else
                            state.Workflow = ConfigureTaskChoiceWorkflowController.Create().Start(scheduler);
                    }
                    break;
            }

        }

        private static bool HandlingIntents(ConsoleState state, IScheduler scheduler, int? surveyId = null)
        {
            if (state.Person.IsIvrAgent())
            {
                return false;
            }
            
            if (state.Intents.Logout)
            {
                state.Workflow = LogoutWorkflowController.Create().Start(scheduler);
                return true;
            }

            if (state.Intents.BreakTypeId != null)
            {
                var breakSurveyId = state.TaskChoice?.Survey?.Id ?? surveyId;
                state.Workflow = BreakOperationController.Create(state.Intents.BreakTypeId.Value, breakSurveyId).Start(scheduler);
                return true;
            }

            if (state.Intents.SelectTaskChoice)
            {
                if (state.Settings.ManualDialTypeSelection)
                {
                    state.Workflow = ConfigureDialTypeWorkflowController.Create().Start(scheduler);
                }
                else
                {
                    state.Workflow = ConfigureTaskChoiceWorkflowController.Create().Start(scheduler);
                }
                return true;
            }

            if (state.Intents.ChangeAutomaticSurveySeamless)
            {
                state.Workflow = ConfigureTaskChoiceWorkflowController.Create().Start(scheduler);
                return true;
            }

            return false;
        }

        private static void StartNextOperation(ConsoleState state, IScheduler scheduler)
        {
            if (state.TaskChoice != null)
                state.Workflow = InterviewDeliveryWorkflowController.Create().Start(scheduler);
            else
                state.Workflow = ConfigureTaskChoiceWorkflowController.Create().Start(scheduler);
        }
        
        private static bool HandlingIvrWorkflowEvent(ConsoleState state, IScheduler scheduler, IvrLastFailedWorkflowType lastFailedWorkflowType)
        {
            if (state.Person.IsIvrAgent())
            {
                state.Workflow = ConfigureIvrWorkflowController.Create(lastFailedWorkflowType).Start(scheduler);
                return true;
            }

            return false;
        }
    }
}