using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Exceptions;
using Confirmit.CatiInterviewer.WorkflowEngine.Extensions;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Telephony
{
    public class ChangeSurveyOnDialerOperationController : BaseOperationController<ChangeSurveyOnDialerOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
        }

        public class StartEvent : IEvent
        {
            public SurveyInfo Survey { get; set; }

            public StartEvent(SurveyInfo survey)
            {
                Survey = survey;
            }
        }

        public class FailedEvent : ITelephonyErrorEvent
        {
            public DialerErrorCode TelephonyError { get; set; }

            public FailedEvent(DialerErrorCode telephonyError)
            {
                TelephonyError = telephonyError;
            }
        }

        public class CompletedEvent : IEvent
        {
            public SurveyInfo Survey { get; set; }

            public CompletedEvent(SurveyInfo survey)
            {
                Survey = survey;
            }
        }

        public static OperationStarter<State> Create(SurveyInfo survey)
        {
            return new OperationStarter<State>(new StartEvent(survey));
        }

        public ChangeSurveyOnDialerOperationController() : base(WorkflowEngine.Common.OperationType.ChangeSurveyOnDialer)
        {
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    scheduler.Schedule("SetCampaignOnDialer", SetCampaignOnDialer, state.Person, state.Telephony.Dialer, e.Survey);
                    break;
                case CompletedEvent e:
                    state.Telephony.CampaignId = e.Survey.CampaignId;
                    break;
            }
        }

        private async Task SetCampaignOnDialer(IDispatcher dispatcher, PersonInfo person, DialerConfiguration configuration, SurveyInfo survey)
        {
            try
            {
                await dispatcher.TelephonyService.SetCampaign(
                    person.CompanyId,
                    (int)configuration.DialerId,
                    survey.CampaignId,
                    person.Id);
                await dispatcher.RaiseEventAsync(new CompletedEvent(survey));
            }
            catch (TelephonyException e)
            {
                await dispatcher.RaiseEventAsync(new FailedEvent(e.Result));
            }

        }
    }
}
