using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Telephony;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Workflows
{
    class SetupTelephonyWorkflowController : BaseWorkflowController<SetupTelephonyWorkflowController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleWorkflowState
        {
            public SurveyInfo SurveyToLogin { get; set; }
            public bool CanReturnToEditTelephonyStepOnError { get; set; }
        }

        public class StartEvent : IEvent
        {
            public SurveyInfo Survey { get; }

            public StartEvent(SurveyInfo survey)
            {
                Survey = survey;
            }
        }

        public class CanceledEvent : IEvent
        {
        }

        public class CompletedEvent : IEvent
        {
        }

        public static OperationStarter<State> Create(SurveyInfo survey)
        {
            return new OperationStarter<State>(new StartEvent(survey));
        }

        public SetupTelephonyWorkflowController() : base(Common.OperationType.SetupTelephonyWorkflow)
        {
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    operation.SurveyToLogin = e.Survey;

                    if (state.TaskChoice.TaskChoice != TaskChoiceMode.SurveyAssignment &&
                        e.Survey?.DialingMode == DialingMode.Predictive && (state.Person.DialType == DialType.Automatic || state.Person.DialType == DialType.Assisted))
                    {
                        operation.Operation = ConfirmOperationController.Create(
                            Incidents.IncompatibleTaskChoiceAndSurveyDialingMode,
                            MessageFactory.CreateCanNotUseTelephonyWarning(e.Survey.Name, e.Survey.ProjectId),
                            ConfirmOption.ContinueWithoutDialer, ConfirmOption.Cancel).Start(scheduler);
                        break;
                    }

                    if (state.Settings.EnableTCPA && state.Person.DialType == DialType.Assisted &&
                        e.Survey != null && e.Survey.DialingMode != DialingMode.Predictive)
                    {
                        operation.Operation = ConfirmOperationController.Create(
                            Incidents.SurveyIsNotPredictiveForAssistedDialType,
                            MessageFactory.CreateSurveyIsNotPredictiveForAssistedDialTypeInfo(e.Survey.Name, e.Survey.ProjectId),
                            ConfirmOption.Logout).Start(scheduler);
                        break;
                    }

                    if (IsNeedToDetectTelephonyConfiguration(state, e.Survey))
                    {
                        operation.Operation = DetectTelephonyConfigurationOperationController.Create(e.Survey).Start(scheduler);
                    }
                    else if (!state.Telephony.DisabledByInterviewer && operation.SurveyToLogin != null)
                    {
                        //we should try to execute a configure telephony operation, because we can start interview from another survey
                        operation.Operation = ConfigureTelephonyWorkflowController.Create(state.Telephony.DisabledByInterviewer, state.Telephony.Dialer, operation.SurveyToLogin).Start(scheduler);
                    }
                    else
                    {
                        scheduler.Schedule(new CompletedEvent());
                    }

                    break;
                case DetectTelephonyConfigurationOperationController.FailedEvent e:
                    if (state.Person.IsIvrAgent())
                    {
                        scheduler.Schedule(new CanceledEvent());
                    }
                    else
                    {
                        operation.Operation = ConfirmOperationController.Create(
                            Incidents.DetectTelephony,
                            e.Message,
                            ConfirmOption.ContinueWithoutDialer, ConfirmOption.Retry, ConfirmOption.Logout).Start(scheduler);
                    }
                    break;
                case ConfirmOperationController.CompletedEvent e:
                    switch (e.Option)
                    {
                        case ConfirmOption.Retry:
                            operation.Operation = DetectTelephonyConfigurationOperationController.Create(operation.SurveyToLogin).Start(scheduler);
                            break;
                        case ConfirmOption.ContinueWithoutDialer:
                            operation.Operation = ConfigureTelephonyWorkflowController.Create(true, null, null).Start(scheduler);
                            break;
                        case ConfirmOption.Logout:
                        case ConfirmOption.Cancel:
                            scheduler.Schedule(new CanceledEvent());
                            break;
                        default:
                            operation.Operation = ConfirmOperationController.Create(
                                Incidents.DetectTelephony,
                                MessageFactory.CreateTelephonyConfigurationProblemError(),
                                ConfirmOption.ContinueWithoutDialer, ConfirmOption.Retry, ConfirmOption.Logout)
                                .Start(scheduler);
                            break;
                    }
                    break;
                case EditTelephonyConfigurationOperationController.CanceledEvent _:
                    scheduler.Schedule(new CanceledEvent());
                    break;
                case DetectTelephonyConfigurationOperationController.CompletedEvent e:
                    if (e.Configuration != null)
                    {
                        state.Telephony.IsDialerReloginNeeded = false;
                        if (state.Telephony.Dialer != null && state.Telephony.Dialer.DialerId == e.Configuration.DialerId)
                        {
                            e.Configuration.ExtensionNumber = state.Telephony.Dialer.ExtensionNumber;
                            e.Configuration.IsLocalExtensionNumber = state.Telephony.Dialer.IsLocalExtensionNumber;

                            operation.Operation = ConfigureTelephonyWorkflowController.Create(false, e.Configuration, e.SurveyToLogin).Start(scheduler);
                        }
                        else
                        {
                            operation.CanReturnToEditTelephonyStepOnError = true;
                            operation.SurveyToLogin = e.SurveyToLogin;
                            if (state.Person.IsIvrAgent())
                            {
                                operation.Operation = ConfigureTelephonyWorkflowController.Create(false, e.Configuration, operation.SurveyToLogin).Start(scheduler);
                            } else if (ShouldLoginToSoftphoneClient(state.Settings.EnableSoftphoneIntegration, state.Person.IsSSOEnabled, state.SoftphoneClient, state.Telephony.Dialer))
                            {
                                operation.Operation = LoginSoftphoneAgentOperationController.Create(e.Configuration).Start(scheduler);
                            }
                            else
                            {
                                operation.Operation = EditTelephonyConfigurationOperationController.Create(e.Configuration).Start(scheduler);
                            }

                        }
                    }
                    else
                    {
                        scheduler.Schedule(new CompletedEvent());
                    }

                    break;
                case EditTelephonyConfigurationOperationController.CompletedEvent e:
                    operation.Operation = ConfigureTelephonyWorkflowController.Create(e.Disabled, e.Configuration, operation.SurveyToLogin).Start(scheduler);
                    break;
                case ConfigureTelephonyWorkflowController.FailedEvent e:
                    if (state.Person.IsIvrAgent())
                    {
                        scheduler.Schedule(new CanceledEvent());
                    } else if (operation.CanReturnToEditTelephonyStepOnError)
                    {
                        operation.Operation = EditTelephonyConfigurationOperationController.Create(e.Configuration).Start(scheduler);
                    }
                    else
                    {
                        operation.Operation = ErrorOperationController.Create(Incidents.ConfigureTelephony, e.Message).Start(scheduler);
                    }
                    break;
                case ConfigureTelephonyWorkflowController.CompletedEvent e:
                    scheduler.Schedule(new CompletedEvent());
                    break;
                case LoginSoftphoneAgentOperationController.CompletedEvent e:
                    operation.Operation = EditTelephonyConfigurationOperationController.Create(e.Configuration).Start(scheduler);
                    break;
                case LoginSoftphoneAgentOperationController.FailedEvent e:
                    operation.Operation = EditTelephonyConfigurationOperationController.Create(e.Configuration).Start(scheduler);
                    break;

            }
        }

        private bool IsNeedToDetectTelephonyConfiguration(ConsoleState state, SurveyInfo survey)
        {
            if (state.Telephony.DisabledByInterviewer)
                return false;

            if (!state.Settings.EnableTelephony)
                return false;

            var dialer = state.Telephony.Dialer;

            if (dialer == null)
                return true;

            if (survey != null && dialer.BoundSurveyId != null && dialer.BoundSurveyId != survey.Id)
                return true;

            if (state.Telephony.IsDialerReloginNeeded)
            {
                return true;
            }

            return false;
        }

        private bool ShouldLoginToSoftphoneClient(bool integrationEnabled, bool personSSOEnabled, SoftphoneClient softphoneClient, DialerConfiguration dialerConfig)
        {
            if (!integrationEnabled)
            {
                return false;
            }

            if (!personSSOEnabled)
            {
                return false;
            }

            // If dialer config already exists that means new config is different from previous one and we need to relogin
            if (dialerConfig != null)
            {
                return true;
            }

            if (softphoneClient != null)
            {
                return false;
            }

            return true;
        }
    }
}
