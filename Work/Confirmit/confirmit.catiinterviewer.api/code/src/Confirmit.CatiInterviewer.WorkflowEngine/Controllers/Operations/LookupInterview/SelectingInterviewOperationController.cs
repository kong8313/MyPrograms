using System;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.LookupInterview
{
    public class SelectingInterviewOperationController : BaseOperationController<SelectingInterviewOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>

        public class State : ConsoleOperationState, IStateWithSurveyInfo
        {
            public bool InProcess { get; set; }
            public Guid Guid { get; set; }
            public SurveyInfo Survey { get; set; }
        }

        public class StartEvent : IEvent { }
        public class CanceledEvent : IEvent
        {
            public Message Message { get; set; }
        }
        public class CompletedEvent : IEvent
        {
            public int InterviewId { get; set; }
            public SurveyInfo Survey { get; set; }
        }

        public class CreateInterviewErrorEvent : MessageEvent
        {
        }

        public static OperationStarter<State> Create()
        {
            return new OperationStarter<State>(new StartEvent());
        }
        
        public SelectingInterviewOperationController() : base(WorkflowEngine.Common.OperationType.SelectingInterview)
        {
        }

        private static async Task GetValuesForLookupInterview(IDispatcher dispatcher, int companyId, string projectId, int interviewId)
        {
            var survey = await dispatcher.SurveyService.GetAsync(companyId, projectId);
            if (survey.State != SurveyState.Open)
            {
                await dispatcher.RaiseEventAsync(new CreateInterviewErrorEvent
                {
                    Message = MessageFactory.CreateSurveyIsClosedWarning(projectId)
                });
                return;
            }
            await dispatcher.RaiseEventAsync(new CompletedEvent { Survey = survey, InterviewId = interviewId });
        }

        private static async Task CreateInterview(IDispatcher dispatcher, PersonInfo person, string projectId)
        {
            int companyId = person.CompanyId;
            var survey = await dispatcher.SurveyService.GetAsync(companyId, projectId);
            if (survey == null)
            {
                await dispatcher.RaiseEventAsync(new CreateInterviewErrorEvent
                {
                    Message = MessageFactory.CreateSurveyNotFoundWarning(projectId)
                });
                return;
            }

            if (survey.State != SurveyState.Open)
            {
                await dispatcher.RaiseEventAsync(new CreateInterviewErrorEvent
                {
                    Message = MessageFactory.CreateSurveyIsClosedWarning(projectId)
                });
                return;
            }

            if (!survey.IsRespondentsDynamicCreationAllowed)
            {
                await dispatcher.RaiseEventAsync(new CreateInterviewErrorEvent()
                {
                    Message = MessageFactory.CreateDynamicRespondentsCreationFeatureDisabledWarning(projectId)
                });
                return;
            }

            var newInterviewId = await dispatcher.InterviewService.CreateNewInterview(companyId, projectId, person);
            if (newInterviewId == null)
            {
                await dispatcher.RaiseEventAsync(new CanceledEvent());
                return;
            }

            await dispatcher.RaiseEventAsync(new CompletedEvent { InterviewId = newInterviewId.Value, Survey = survey });
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent _:
                    operation.Guid = Guid.NewGuid();
                    break;
                case SelectInterviewEvent e:
                    operation.InProcess = true;
                    operation.UpdateOperationStartTime();
                    scheduler.Schedule("SelectInterview", GetValuesForLookupInterview, state.Person.CompanyId, e.ProjectId, e.InterviewId);
                    break;

                case CreateInterviewEvent e:
                    operation.InProcess = true;
                    operation.UpdateOperationStartTime();
                    scheduler.Schedule("CreateInterview", CreateInterview, state.Person, e.ProjectId);
                    break;

                case CreateInterviewErrorEvent e:
                    operation.InProcess = false;
                    break;
                
                case IOperationCancelingIntentEvent e when e.Active && !operation.InProcess:
                    scheduler.Schedule(new CanceledEvent());
                    break;
                
                case SelectManualSurveyEvent e:
                    operation.Survey = e.Survey;
                    break;
            }
        }
    }
}