using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.LookupInterview
{
    public class NoCallsOperationController : BaseOperationController<NoCallsOperationController.State>
    {
        public NoCallsOperationController() : base(WorkflowEngine.Common.OperationType.NoCalls)
        {

        }

        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
            public bool InLoadingState { get; set; }
            public string ReasonCode { get; set; }
        }
        public class StartEvent : IEvent { }
        public class CanceledEvent : IEvent { }
        public class CompletedEvent : IEvent { }
        public class ResolveReasonEvent : IEvent
        {
            public string ReasonCode { get; set; }
        }

        public static OperationStarter<State> Create()
        {
            return new OperationStarter<State>(new StartEvent());
        }

        private static async Task GetNoCallsReason(IDispatcher dispatcher, int companyId, string projectId)
        {
            if (!string.IsNullOrEmpty(projectId))
            {
                var survey = await dispatcher.SurveyService.GetAsync(companyId, projectId);
                if (survey.State != SurveyState.Open)
                {
                    await dispatcher.RaiseEventAsync(new ResolveReasonEvent() { ReasonCode = MessageCode.SurveyIsClosed });
                    return;
                }
            }
            await dispatcher.RaiseEventAsync(new ResolveReasonEvent());
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent _:
                    operation.InLoadingState = true;
                    scheduler.Schedule("GetNoCallsReason", GetNoCallsReason, state.Person.CompanyId, state.TaskChoice.Survey?.ProjectId);
                    break;
                case ResolveReasonEvent e:
                    operation.InLoadingState = false;
                    operation.ReasonCode = e.ReasonCode;
                    break;
                case ScheduleCallEvent _:
                    scheduler.Schedule(new CompletedEvent());
                    break;
                case IIntentEvent e when e.Active:
                    scheduler.Schedule(new CanceledEvent());
                    break;
            }
        }
    }
}
