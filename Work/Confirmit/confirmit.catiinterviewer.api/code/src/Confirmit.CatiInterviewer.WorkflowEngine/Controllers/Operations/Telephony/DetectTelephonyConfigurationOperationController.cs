using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Controllers.Operations.Telephony
{
    public class DetectTelephonyConfigurationOperationController : BaseOperationController<DetectTelephonyConfigurationOperationController.State>
    {
        /// <remarks>
        /// Note: this class is serialized and stored in database, all changes should be backward-compatible.
        /// Only add new fields, not rename or delete existing. 
        /// </remarks>
        public class State : ConsoleOperationState { }

        public class StartEvent : IEvent
        {
            public StartEvent(SurveyInfo survey)
            {
                Survey = survey;
            }

            public SurveyInfo Survey { get; }
        }

        public class FailedEvent : IEvent
        {
            public FailedEvent(Message message)
            {
                Message = message;
            }

            public Message Message { get; }
        }

        public class CompletedEvent : IEvent
        {
            public CompletedEvent(DialerConfiguration configuration, SurveyInfo surveyToLogin)
            {
                Configuration = configuration;
                SurveyToLogin = surveyToLogin;
            }

            public DialerConfiguration Configuration { get; }
            public SurveyInfo SurveyToLogin { get; }
        }

        public static OperationStarter<State> Create(SurveyInfo survey)
        {
            return new OperationStarter<State>(new StartEvent(survey));
        }

        public DetectTelephonyConfigurationOperationController() : base(WorkflowEngine.Common.OperationType.DetectTelephonyConfiguration)
        {
        }

        public override void Reduce(ConsoleState state, State operation, IEvent evt, IScheduler scheduler)
        {
            switch (evt)
            {
                case StartEvent e:
                    scheduler.Schedule("DetectTelephonyConfiguration", DetectTelephonyConfiguration, state, e.Survey);
                    break;

            }
        }

        private async Task DetectTelephonyConfiguration(IDispatcher dispatcher, ConsoleState state, SurveyInfo survey)
        {
            var surveyToLogin = survey ?? await dispatcher.SurveyService.GetDefaultTelephonySurveyAsync(state.Person.CompanyId, state.Person.Id);

            if (surveyToLogin == null)
            {
                await dispatcher.RaiseEventAsync(new CompletedEvent(null, null));
                return;
            }

            var stationInfo = StationInfoParser.TryParse(state.Telephony.StationId) ?? new StationInfo();
            
            var availableDialerIds = (await dispatcher.TelephonyService.GetAllDialers(state.Person.CompanyId))
                .Where(d => d.IsActive && d.DialType == state.Person.DialType).Select(x=>x.Id).ToArray();

            //Detect dialer
            var (dialerId, boundSurveyId) = await GetDialerConfiguration(dispatcher, state, survey, stationInfo, availableDialerIds);

            if (dialerId == null)
            {
                await dispatcher.RaiseEventAsync(new CompletedEvent(null, null));
                return;
            }

            var dialer = await dispatcher.TelephonyService.GetDialer(state.Person.CompanyId, (int)dialerId);

            if (dialer == null)
            {
                await dispatcher.RaiseEventAsync(
                    new FailedEvent(MessageFactory.CreateConfiguredDialerIdDoesNotExistError((int)dialerId)));
                return;
            }

            if (dialer.DialType != state.Person.DialType)
            {
                await dispatcher.RaiseEventAsync(
                    new FailedEvent(MessageFactory.CreateConfiguredDialerIdDoesNotMatchInterviewerDialTypeError((int)dialerId, dialer.DialType, state.Person.DialType)));
                return;
            }

            if (!dialer.IsActive)
            {
                await dispatcher.RaiseEventAsync(
                    new FailedEvent(MessageFactory.CreateConfiguredDialerIdIsntActivatedError((int)dialerId)));
                return;
            }

            //Detect extension number 
            if (stationInfo.IsLocal && stationInfo.DialerId != dialerId)
            {
                dispatcher.Logger.LogWarning($"Detected dialer id({dialerId}) conflicts with Console station id = {stationInfo}). IsLocal will be forced to [false].");
                stationInfo.IsLocal = false;
            }

            var dialerConfigurationParameters = await dispatcher.TelephonyService.GetDialerConfiguration(state.Person.CompanyId, (int)dialerId);
            if (!dialerConfigurationParameters.IsPersonModeSupported(state.TaskChoice.TaskChoice))
            {
                await dispatcher.RaiseEventAsync(
                    new FailedEvent(MessageFactory.CreateConfiguredDialerIdDoesNotSupportTaskChoiceError((int)dialerId, state.TaskChoice.TaskChoice)));
                return;
            }

            var configuration = new DialerConfiguration() {
                DialerId = dialer.Id,
                BoundSurveyId = boundSurveyId,
                AvailableDialerIds = availableDialerIds,
                ExtensionNumber = stationInfo.ExtensionNumber ?? "",
                IsLocalExtensionNumber = stationInfo.IsLocal,
                DialType = dialer.DialType,
                IsReloginNeededOnSurveyChange = dialerConfigurationParameters.IsReloginNeededOnCampaignChange,
                IsDynamicExtensionNumberAllowed = dialerConfigurationParameters.IsDynamicExtensionNumberAllowed(stationInfo.IsLocal),
                IsPauseOrResumePlaybackSupported = dialerConfigurationParameters.IsPauseOrResumePlaybackSupported
            };

            await dispatcher.RaiseEventAsync(new CompletedEvent(configuration, surveyToLogin));
        }

        private static async Task<(int? dialerId, int? boundSurveyId)> GetDialerConfiguration(IDispatcher dispatcher,
            ConsoleState state, SurveyInfo survey,
            StationInfo stationInfo, int[] availableDialerIds)
        {
            var callCenter = await dispatcher.CallCenterService.GetAsync(state.Person.CompanyId, state.Person.CallCenterId);

            if (callCenter.DialerIds.Length == 1)
            {
                return (callCenter.DialerIds[0], null);
            }

            if (callCenter.DialerIds.Length > 1)
            {
                if (survey == null)
                {
                    var dialerIdSelectedAndAvailable = availableDialerIds.Intersect(callCenter.DialerIds).FirstOrDefault();
                    // No dialers from the list available so select first for proper error notification
                    if (dialerIdSelectedAndAvailable == 0)
                    {
                        dialerIdSelectedAndAvailable = callCenter.DialerIds[0];
                    }
                    return (dialerIdSelectedAndAvailable, null);
                }

                return (await dispatcher.TelephonyService.GetActiveDialerIdForSurveyAsync(state.Person.CompanyId, survey.Id,
                    state.Person.DialType, callCenter.DialerIds), survey.Id);
            }

            if (!state.Settings.IgnoreDialerIdFromStationId && stationInfo.DialerId != 0)
            {
                return (stationInfo.DialerId, null);
            }

            if (survey != null)
            {
                return (await dispatcher.TelephonyService.GetActiveDialerIdForSurveyAsync(state.Person.CompanyId, survey.Id,
                    state.Person.DialType, Array.Empty<int>()), survey.Id);
            }

            if (availableDialerIds.Length > 0)
            {
                return (availableDialerIds.First(), null);
            }

            return (null, null);
        }
    }
}
