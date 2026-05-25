using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.ConfigureTaskChoice;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Extensions;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using DialingMode = Confirmit.NetCore.Cati.Framework.Common.DialingMode;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows
{
    public class ConfigureTaskChoiceWorkflowController : BaseWorkflowController<ConfigureTaskChoiceWorkflowController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleWorkflowState { }

        public class StartEvent : IEvent { }

        public class CanceledEvent : IEvent { }
        public class ReturnedEvent : IEvent { }
        public class FailedEvent : IEvent { }
        public class CompletedEvent : IEvent { }

        public static OperationStarter<State> Create()
        {
            return new OperationStarter<State>(new StartEvent());
        }

        public ConfigureTaskChoiceWorkflowController() : base(Common.OperationType.ConfigureTaskChoiceWorkflow)
        {
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent _:
                    if (IsSelectingTaskChoiceNeeded(state))
                    {
                        operation.Operation = SelectingTaskChoiceOperationController.Create().Start(scheduler);
                    }
                    else
                    {
                        operation.Operation = GetTaskChoiceSpecificOperation(state, state.Person.TaskChoice).Start(scheduler);
                    }
                    break;
                case SelectingTaskChoiceOperationController.ReturnedEvent _:
                    scheduler.Schedule(new ReturnedEvent());
                    break;
                case SelectingTaskChoiceOperationController.CanceledEvent _:
                    scheduler.Schedule(new CanceledEvent());
                    break;
                case SelectingSurveyOperationController.CancelEvent _:
                case SetupTelephonyWorkflowController.CanceledEvent _:
                    scheduler.Schedule(new CanceledEvent());
                    break;
                case SelectingTaskChoiceOperationController.CompletedEvent e:
                    operation.Operation = GetTaskChoiceSpecificOperation(state, e.SelectedTaskChoice).Start(scheduler);
                    break;
                case SelectingSurveyOperationController.CompletedEvent e:
                    operation.Operation = ApplyingTaskChoiceSettingsOperationController.Create(TaskChoiceMode.SurveyAssignment, e.SurveyId).Start(scheduler);
                    break;
                case ApplyingTaskChoiceSettingsOperationController.CompletedEvent _:
                    switch (state.TaskChoice.TaskChoice)
                    {
                        case TaskChoiceMode.Manual:
                        case TaskChoiceMode.SurveyAssignment when state.TaskChoice.Survey.DialingMode == DialingMode.Manual:
                            scheduler.Schedule(new CompletedEvent());
                            break;
                        default:
                            operation.Operation = SetupTelephonyWorkflowController.Create(state.TaskChoice.Survey).Start(scheduler);
                            break;
                    }
                    break;
                case ApplyingTaskChoiceSettingsOperationController.FailedEvent e:
                    operation.Operation = ConfirmOperationController.Create(Incidents.SurveyIsClosed, e.Message, ConfirmOption.Logout).Start(scheduler);
                    break;
                case ConfirmOperationController.CompletedEvent e when e.Option == ConfirmOption.Logout:
                    scheduler.Schedule(new CanceledEvent());
                    break;
                case SetupTelephonyWorkflowController.CompletedEvent _:
                    scheduler.Schedule(new CompletedEvent());
                    break;
            }
        }

        private IOperationStarter<ConsoleOperationState> GetTaskChoiceSpecificOperation(ConsoleState state, TaskChoiceMode taskChoice)
        {
            if (taskChoice != TaskChoiceMode.SurveyAssignment)
            {
                return ApplyingTaskChoiceSettingsOperationController.Create(taskChoice);
            }
            else if (state.Person.AutomaticSurveyId != null)
            {
                return ApplyingTaskChoiceSettingsOperationController.Create(TaskChoiceMode.SurveyAssignment, state.Person.AutomaticSurveyId);
            }
            else
            {
                if (state.Settings.ManualDialTypeSelection)
                {
                    // Need to reset intent because it is used as change dialtype button in selecting survey screen
                    state.Intents.SelectTaskChoice = false;
                }
                return SelectingSurveyOperationController.Create();
            }

        }

        private bool IsSelectingTaskChoiceNeeded(ConsoleState state)
        {
            return state.Person.DialType == DialType.Manual && state.Settings.EnforceManualSelectionForCellPhonePerson
                || state.Person.DialType == DialType.Assisted && state.Settings.EnableTCPA
                || state.Person.TaskChoicePermissions.Count() > 0 && (state.TaskChoice == null || state.Intents.SelectTaskChoice);
        }
    }
}
