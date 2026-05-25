using System;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.ConfigureTaskChoice
{
    public class SelectingSurveyOperationController : BaseOperationController<SelectingSurveyOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
            public bool InProcess { get; set; }
        }

        public SelectingSurveyOperationController() : base(WorkflowEngine.Common.OperationType.SelectingSurvey)
        {
        }

        public class SelectSurveyWarningEvent : MessageEvent
        {
        }

        public class StartEvent : IEvent { }
        public class CancelEvent : IEvent { }
        public class CompletedEvent : IEvent
        {
            public int SurveyId { get; set; }
        }

        public static OperationStarter<State> Create()
        {
            return new OperationStarter<State>(new StartEvent());
        }

        private static async Task ResolveSelectedSurvey(IDispatcher dispatcher, int companyId, string projectId)
        {
            var survey = await dispatcher.SurveyService.GetAsync(companyId, projectId);
            if (survey.State != SurveyState.Open)
            {
                await dispatcher.RaiseEventAsync(new SelectSurveyWarningEvent
                {
                    Message = MessageFactory.CreateSurveyIsClosedWarning(projectId)
                });
                return;
            }
            await dispatcher.RaiseEventAsync(new CompletedEvent() { SurveyId = survey.Id });
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent:
                    if (state.TaskChoice != null)
                    {
                        state.TaskChoice.Survey = null;

                    }
                    break;
                case SelectSurveyEvent e:
                    operation.InProcess = true;
                    operation.UpdateOperationStartTime();
                    scheduler.Schedule("ResolveSelectedSurvey", ResolveSelectedSurvey, state.Person.CompanyId, e.ProjectId);
                    break;
                case SelectSurveyWarningEvent _:
                    operation.InProcess = false;
                    break;
                case IOperationCancelingIntentEvent e when e.Active && !operation.InProcess:
                    scheduler.Schedule(new CancelEvent());
                    break;
            }
        }
    }
}
