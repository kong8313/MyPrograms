using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Extensions;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.ConfigureTaskChoice
{
    public class SelectingTaskChoiceOperationController : BaseOperationController<SelectingTaskChoiceOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
            public bool IsFinishing { get; set; }
        }
        public SelectingTaskChoiceOperationController() : base(WorkflowEngine.Common.OperationType.SelectingTaskChoice)
        {

        }

        public class StartEvent : IEvent { }

        public class CanceledEvent : IEvent { }
        
        public class ReturnedEvent : IEvent { }
        
        public class CompletedEvent : IEvent
        {
            public TaskChoiceMode SelectedTaskChoice { get; }
            public CompletedEvent(TaskChoiceMode selectedTaskChoice)
            {
                SelectedTaskChoice = selectedTaskChoice;
            }
        }


        public static OperationStarter<State> Create()
        {
            return new OperationStarter<State>(new StartEvent());
        }

        public async Task UpdateTaskChoice(IDispatcher dispatcher, TaskChoiceMode taskChoice)
        {
            await dispatcher.PersonService.SetSelectedTaskChoiceMode(dispatcher.CompanyId, dispatcher.PersonId, taskChoice);
            await dispatcher.RaiseEventAsync(new CompletedEvent(taskChoice));
        }
        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent _:
                    if (state.Person.DialType == DialType.Manual && state.Settings.EnforceManualSelectionForCellPhonePerson)
                    {
                        scheduler.Schedule(new SelectTaskChoiceEvent() { TaskChoice = TaskChoiceMode.Manual });
                    }
                    else if (state.Person.DialType == DialType.Assisted && state.Settings.EnableTCPA)
                    {
                        scheduler.Schedule(new SelectTaskChoiceEvent() { TaskChoice = TaskChoiceMode.SurveyAssignment });
                    }
                    else if (state.Person.TaskChoicePermissions.Count() == 1)
                    {
                        scheduler.Schedule(new SelectTaskChoiceEvent() { TaskChoice = state.Person.TaskChoicePermissions.GetFirstAllowed() });
                    }
                    break;
                case ReturnFromTaskChoiceEvent _:
                    scheduler.Schedule(new ReturnedEvent());
                    break;
                case UpdateLogoutIntentEvent e when e.Active && !operation.IsFinishing:
                    scheduler.Schedule(new CanceledEvent());
                    break;
                case SelectTaskChoiceEvent e:
                    state.Person.TaskChoice = e.TaskChoice;
                    state.TaskChoice = new TaskChoiceSettings() { TaskChoice = e.TaskChoice };
                    scheduler.Schedule("SetSelectedTaskChoice", UpdateTaskChoice, e.TaskChoice);
                    // Sets SelectingTaskChoiceOperation to waiting while db being updated
                    operation.IsFinishing = true;
                    operation.UpdateOperationStartTime();
                    break;
            }
        }
    }
}
