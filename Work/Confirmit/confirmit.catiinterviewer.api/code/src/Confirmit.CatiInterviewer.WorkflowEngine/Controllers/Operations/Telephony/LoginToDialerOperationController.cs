using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Events;
using Confirmit.CatiInterviewer.WorkflowEngine.Events.Aspects;
using Confirmit.CatiInterviewer.WorkflowEngine.Exceptions;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using DialingMode = Confirmit.NetCore.Cati.Framework.Common.DialingMode;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Telephony
{
    public class LoginToDialerOperationController : BaseOperationController<LoginToDialerOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState
        {
            public DialerConfiguration Configuration { get; set; }
            public SurveyInfo Survey { get; set; }
            public bool IsPredictive { get; set; }
        }

        public class StartEvent : IEvent
        {
            public DialerConfiguration Configuration { get; }
            public SurveyInfo Survey { get; }

            public StartEvent(DialerConfiguration configuration, SurveyInfo survey)
            {
                Configuration = configuration;
                Survey = survey;
            }
        }

        public class FailedEvent : ITelephonyErrorEvent
        {
            public DialerErrorCode TelephonyError { get; set; }
            public string MessageCode { get; set; }

            public FailedEvent(DialerErrorCode telephonyError, string messageCode = null)
            {
                TelephonyError = telephonyError;
                MessageCode = messageCode;
            }
        }

        public class CompletedEvent : IEvent
        {
            public DialerConfiguration Configuration { get; }
            public SurveyInfo Survey { get; }
            public bool IsPredictive { get; }

            public CompletedEvent(DialerConfiguration configuration, SurveyInfo survey, bool isPredictive)
            {
                Configuration = configuration;
                Survey = survey;
                IsPredictive = isPredictive;
            }
        }

        public static OperationStarter<State> Create(DialerConfiguration configuration, SurveyInfo survey)
        {
            return new OperationStarter<State>(new StartEvent(configuration, survey));
        }

        public LoginToDialerOperationController() : base(WorkflowEngine.Common.OperationType.LoginToDialer)
        {
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    state.Telephony.Error = DialerErrorCode.Success;
                    operation.Configuration = e.Configuration;
                    operation.Survey = e.Survey;

                    operation.IsPredictive = e.Survey.DialingMode == DialingMode.Predictive &&
                                             (state.Person.DialType == DialType.Automatic || state.Person.DialType == DialType.Assisted);

                    if (operation.IsPredictive && state.TaskChoice.TaskChoice != TaskChoiceMode.SurveyAssignment)
                    {
                        throw new Exception("Predictive dialing can only be used when working in the survey selection interviewing mode.");
                    }

                    scheduler.Schedule("LoginToDialer", LoginToDialer, state.Person, e.Configuration, e.Survey, operation.IsPredictive);
                    break;
                case AgentStateEvent e:
                    switch (e.AgentState)
                    {
                        case AgentState.LOGGEDIN:
                        case AgentState.READY:
                            if (operation.Configuration.DialerId != e.DialerId 
                                && e.DialerId > 0 
                                && operation.Configuration.AvailableDialerIds != null
                                && operation.Configuration.AvailableDialerIds.Contains(e.DialerId))
                            {
                                // Dialer can override dialer ID that interviewer is logged in to during login
                                operation.Configuration.DialerId = e.DialerId;
                            }
                            
                            state.Telephony.Dialer = operation.Configuration;
                            state.Telephony.CampaignId = operation.Survey.CampaignId;
                            state.Telephony.IsPredictive = operation.IsPredictive;
                            scheduler.Schedule("SetupAgentOnDialer", SetupAgentOnDialer, state.Person, e.AgentState, operation);
                            break;
                        case AgentState.LOGGEDOUT:
                            scheduler.Schedule(new FailedEvent(DialerErrorCode.AgentIsNotLoggedin, MessageCode.WrongExtensionOrTelephoneNumber));
                            break;
                    }
                    break;

            }
        }

        private async Task SetupAgentOnDialer(IDispatcher dispatcher, PersonInfo person, AgentState agentState, State operation)
        {
            if (operation.IsPredictive)
            {
                var groups = await dispatcher.PersonService.GetGroups(person.CompanyId, person.Id);
                await dispatcher.TelephonyService.SetGroups(person.CompanyId, operation.Configuration.DialerId, operation.Survey.CampaignId, person.Id, groups);
            }
            else if (agentState != AgentState.READY)
            {
                await dispatcher.TelephonyService.GoReady(person.CompanyId, operation.Configuration.DialerId,
                    operation.Survey.CampaignId, person.Id);
            }

            await dispatcher.RaiseEventAsync(new CompletedEvent(operation.Configuration, operation.Survey, operation.IsPredictive));
        }

        private async Task LoginToDialer(IDispatcher dispatcher, PersonInfo person, DialerConfiguration configuration, SurveyInfo survey, bool isPredictive)
        {
            try
            {
                var attributes = new Dictionary<string, string>
                {
                    {"Location", person.Location ?? ""},
                    {"CallCenterId", person.CallCenterId.ToString(CultureInfo.InvariantCulture)}
                };

                var result = await dispatcher.TelephonyService.Login(
                    person.CompanyId,
                    configuration.DialerId,
                    survey.CampaignId,
                    person.Id,
                    person.Name,
                    person.AgentType,
                    configuration.ExtensionNumber,
                    null,
                    isPredictive,
                    configuration.IsLocalExtensionNumber,
                    attributes);

                if (result == DialerErrorCode.AgentAlreadyLoggedIn)
                {
                    await dispatcher.RaiseEventAsync(new MessageEvent { Message = MessageFactory.CreateAgentAlreadyLoggedInToDialerWarning(configuration.DialerId) });

                    // Try GoReady, and continue to work with the agent
                    // In fact the following code is the same as in 
                    // \\Projects\Units\bv7\Multimode_V14\BvCallHandlerLibrary\MNTCILibraryEvents.cs
                    // (//EndLogin event). Probably the merge of these to methods will be made 
                    // along with dialer code refactoring. Not now.
                    // Note, campaignId can be "" at this point. It means that 
                    // user was logged in via RCLogin, so neither survey nor interview were defined.
                    await dispatcher.TelephonyService.GoReady(
                        person.CompanyId,
                        configuration.DialerId,
                        survey.CampaignId,
                        person.Id);
                    //forcibly raise AgentStateEvent to receive AgentState.Ready because dialer service skip AgentState.READY 
                    await dispatcher.RaiseEventAsync(new AgentStateEvent(configuration.DialerId, survey.CampaignId, AgentState.READY));
                }
            }
            catch (TelephonyException e)
            {
                await dispatcher.RaiseEventAsync(new FailedEvent(e.Result));
            }

        }
    }
}
