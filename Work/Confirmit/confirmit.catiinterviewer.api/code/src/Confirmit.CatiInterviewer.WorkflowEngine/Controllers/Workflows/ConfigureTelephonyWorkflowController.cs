using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Telephony;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using DialingMode = Confirmit.NetCore.Cati.Framework.Common.DialingMode;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows
{
    public class ConfigureTelephonyWorkflowController : BaseWorkflowController<ConfigureTelephonyWorkflowController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleWorkflowState
        {
            public DialerConfiguration Configuration { get; set; }
            public SurveyInfo Survey { get; set; }
        }

        public class StartEvent : IEvent
        {
            public bool Disable { get; set; }
            public DialerConfiguration Configuration { get; set; }
            public SurveyInfo Survey { get; set; }

            public StartEvent(bool disable, DialerConfiguration configuration, SurveyInfo survey)
            {
                Disable = disable;
                Configuration = configuration;
                Survey = survey;
            }

        }

        public class FailedEvent : ITelephonyErrorEvent, IUserMessageEvent
        {
            public FailedEvent(DialerConfiguration configuration, DialerErrorCode telephonyError, Message message = null)
            {
                Configuration = configuration;
                TelephonyError = telephonyError;
                Message = message;
            }

            public DialerConfiguration Configuration { get; }
            public DialerErrorCode TelephonyError { get; }
            public Message Message { get; set; }
            public string Description => $"ConfigureTelephonyFailed[{TelephonyError}]";
        }

        public class CompletedEvent : IEvent
        {
        }

        public ConfigureTelephonyWorkflowController() : base(Common.OperationType.ApplyTelephonyWorkflow)
        {
        }

        public static OperationStarter<State> Create(bool disable, DialerConfiguration configuration, SurveyInfo survey)
        {
            return new OperationStarter<State>(new StartEvent(disable, configuration, survey));
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    operation.Configuration = e.Configuration;
                    operation.Survey = e.Survey;

                    state.Telephony.DisabledByInterviewer = e.Disable;

                    if (IsLogoutNeeded(state, e.Configuration, e.Survey))
                    {
                        operation.Operation = LogoutFromDialerOperationController.Create().Start(scheduler);
                    }
                    else if (IsSetCampaignNeeded(state, e.Configuration, e.Survey))
                    {
                        operation.Operation = ChangeSurveyOnDialerOperationController.Create(e.Survey).Start(scheduler);
                    }
                    else if (IsLoginNeeded(state, e.Configuration, e.Survey))
                    {
                        operation.Operation = LoginToDialerOperationController.Create(e.Configuration, e.Survey).Start(scheduler);
                    }
                    else
                    {
                        scheduler.Schedule(new CompletedEvent());
                    }
                    break;
                case ChangeSurveyOnDialerOperationController.CompletedEvent _:
                    scheduler.Schedule(new CompletedEvent());
                    break;
                case LogoutFromDialerOperationController.CompletedEvent _:
                    if (IsLoginNeeded(state, operation.Configuration, operation.Survey))
                    {
                        operation.Operation = LoginToDialerOperationController.Create(operation.Configuration, operation.Survey).Start(scheduler);
                    }
                    else
                    {
                        scheduler.Schedule(new CompletedEvent());
                    }
                    break;
                case LoginToDialerOperationController.CompletedEvent _:
                    scheduler.Schedule(new CompletedEvent());
                    break;
                case LoginToDialerOperationController.FailedEvent e:
                    var message = e.MessageCode == MessageCode.WrongExtensionOrTelephoneNumber
                        ? MessageFactory.CreateWrongExtensionOrTelephonyNumberError()
                        : MessageFactory.CreateTelephonyProblemError(e.TelephonyError, state.Telephony.StationId);
                    scheduler.Schedule(new FailedEvent(operation.Configuration, e.TelephonyError, message));
                    break;
                case ChangeSurveyOnDialerOperationController.FailedEvent _:
                case LogoutFromDialerOperationController.FailedEvent _:
                    var telephonyError = ((ITelephonyErrorEvent)evt).TelephonyError;
                    scheduler.Schedule(new FailedEvent(operation.Configuration, telephonyError, MessageFactory.CreateTelephonyProblemError(telephonyError, state.Telephony.StationId)));
                    break;
            }
        }

        private bool IsLogoutNeeded(ConsoleState state, DialerConfiguration configuration, SurveyInfo survey)
        {
            if (state.Telephony.Dialer == null)
                return false;

            if (configuration == null)
                return true;

            if (state.Telephony.Dialer.DialerId != configuration.DialerId)
                return true;

            bool isNewSurveyPredictive = survey.DialingMode == DialingMode.Predictive && (state.Person.DialType == DialType.Automatic || state.Person.DialType == DialType.Assisted);

            if (state.Telephony.IsPredictive != isNewSurveyPredictive)
                return true;

            if (state.Telephony.CampaignId != survey.CampaignId && state.Telephony.Dialer.IsReloginNeededOnSurveyChange)
                return true;

            return false;
        }

        private bool IsSetCampaignNeeded(ConsoleState state, DialerConfiguration configuration, SurveyInfo survey)
        {
            if (state.Telephony.Dialer == null)
                return false;

            if (configuration == null)
                return false;

            if (state.Telephony.CampaignId != survey.CampaignId)
                return true;

            return false;
        }

        private bool IsLoginNeeded(ConsoleState state, DialerConfiguration configuration, SurveyInfo survey)
        {
            return configuration != null && state.Telephony.Dialer == null;
        }
    }
}
