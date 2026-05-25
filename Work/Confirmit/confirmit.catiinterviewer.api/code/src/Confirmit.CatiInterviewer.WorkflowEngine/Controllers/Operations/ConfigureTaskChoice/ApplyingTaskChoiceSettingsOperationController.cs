using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.ConfigureTaskChoice
{
    public class ApplyingTaskChoiceSettingsOperationController : BaseOperationController<ApplyingTaskChoiceSettingsOperationController.State>
    {
        public ApplyingTaskChoiceSettingsOperationController() : base(WorkflowEngine.Common.OperationType.ApplyingTaskChoice)
        {
        }

        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState { }

        public class StartEvent : IEvent
        {
            public TaskChoiceMode TaskChoice { get; }
            public int? SurveyId { get; }

            public StartEvent(TaskChoiceMode taskChoice, int? surveyId)
            {
                TaskChoice = taskChoice;
                SurveyId = surveyId;
            }
        }

        public class FailedEvent : IEvent
        {
            public Message Message { get; set; }
        }

        private class UpdateTaskChoiceEvent : IEvent
        {
            public TaskChoiceSettings TaskChoiceSettings { get; }

            public UpdateTaskChoiceEvent(TaskChoiceSettings taskChoiceSettings)
            {
                TaskChoiceSettings = taskChoiceSettings;
            }
        }

        public class CompletedEvent : IEvent { }

        public static OperationStarter<State> Create(TaskChoiceMode taskChoice, int? surveyId = null)
        {
            return new OperationStarter<State>(new StartEvent(taskChoice, surveyId));
        }

        private static async Task ApplyingTaskChoiceSettings(IDispatcher dispatcher, ConsoleState state, TaskChoiceMode taskChoice, int? surveyId)
        {
            SurveyInfo survey = null;

            if (surveyId != null)
            {
                survey = await dispatcher.SurveyService.GetAsync(state.Person.CompanyId, (int)surveyId);

                if (taskChoice == TaskChoiceMode.SurveyAssignment && survey.State != SurveyState.Open)
                {
                    await dispatcher.RaiseEventAsync(new FailedEvent()
                    {
                        Message = MessageFactory.CreateSurveyIsClosedError(survey.Name, survey.ProjectId)
                    });
                    return;
                }

            }

            var settings = new TaskChoiceSettings(taskChoice, survey);

            await dispatcher.RaiseEventAsync(new UpdateTaskChoiceEvent(settings));

            await dispatcher.PersonService.ConfigureCallDelivery(state.Person.CompanyId, state.Person.Id);

            await dispatcher.RaiseEventAsync(new CompletedEvent());
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    scheduler.Schedule("ApplyingTaskChoiceSettings", ApplyingTaskChoiceSettings, state, e.TaskChoice, e.SurveyId);
                    break;
                case UpdateTaskChoiceEvent e:
                    state.TaskChoice = e.TaskChoiceSettings;
                    break;
            }
        }
    }
}
