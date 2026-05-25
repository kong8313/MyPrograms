using System;
using System.Threading.Tasks;
using AuthoringService;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring;
using Confirmit.CatiSupervisor.Api.Domain.Services.WebServices;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using MultimodeSupervisorService;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Monitoring
{
    public class AudioMonitoringService : IAudioMonitoringService
    {
        private readonly AudioMonitoringQueries _audioMonitoringQueries;
        private readonly ITaskQueries _taskQueries;
        private readonly ISupervisorService _supervisorService;
        private readonly SupervisorServiceFactory _supervisorServiceFactory;
        private readonly ToggleSettingsProvider _toggleSettingsProvider;
        private readonly MonitoringSettingsProvider _monitoringSettingsProvider;
        private readonly PersonMonitoringQueries _personMonitoringQueries;
        private readonly ILiveMonitoringService _liveMonitoringService;

        public AudioMonitoringService(AudioMonitoringQueries audioMonitoringQueries,
            ITaskQueries taskQueries,
            ISupervisorService supervisorService,
            ToggleSettingsProvider toggleSettingsProvider,
            MonitoringSettingsProvider monitoringSettingsProvider,
            SupervisorServiceFactory supervisorServiceFactory,
            PersonMonitoringQueries personMonitoringQueries, 
            ILiveMonitoringService liveMonitoringService)
        {
            _audioMonitoringQueries = audioMonitoringQueries;
            _taskQueries = taskQueries;
            _supervisorService = supervisorService;
            _toggleSettingsProvider = toggleSettingsProvider;
            _monitoringSettingsProvider = monitoringSettingsProvider;
            _supervisorServiceFactory = supervisorServiceFactory;
            _personMonitoringQueries = personMonitoringQueries;
            _liveMonitoringService = liveMonitoringService;
        }

        public async Task StartAudioMonitoring(int companyId, string supervisorName, int interviewerId, string telephoneNumber)
        {
            var interviewerActivityData = await _taskQueries.GetInterviewerActivityData(companyId, interviewerId);
            if (interviewerActivityData == null)
            {
                throw new InvalidOperationException($"Trying to start audio monitoring for interviewer #{interviewerId} who is not logged in");
            }

            if (await _liveMonitoringService.IsLiveMonitoringEnabled(companyId, interviewerActivityData))
            {
                await _supervisorServiceFactory.Create(companyId).StartMonitorAsync(supervisorName, interviewerId, telephoneNumber);
                await _personMonitoringQueries.SetTelephoneNumber(companyId, supervisorName, telephoneNumber);
            }
            else
            {
                throw new InvalidOperationException($"Audio monitoring not permitted for interviewer #{interviewerId}");
            }
        }

        public async Task StopAudioMonitoring(int companyId, string supervisorName, int interviewerId)
        {
            if (await DoesAudioSessionExist(companyId, interviewerId))
            {
                await _supervisorServiceFactory.Create(companyId).StopMonitorAsync(supervisorName, interviewerId);
                await _personMonitoringQueries.SetTelephoneNumber(companyId, supervisorName, null);
            }
        }

        public async Task SetAudioMonitoringMode(int companyId, string supervisorName, int interviewerId, MonitorMode monitorMode)
        {
            if (await DoesAudioSessionExist(companyId, interviewerId))
            {
                await _supervisorService.SetLiveMonitoringModeAsync(supervisorName, interviewerId, monitorMode);
            }
        }

        public async Task<AudioMonitoringStatus> GetAudioMonitoringStatus(int companyId, int interviewerId)
        {
            var result = new AudioMonitoringStatus();

            var interviewerActivityData = await _taskQueries.GetInterviewerActivityData(companyId, interviewerId);

            if (interviewerActivityData == null)
            {
                return result;
            }

            var isUsingDialer = interviewerActivityData.LoggedInToDialerState == (byte)LoginState.LOGGED_IN || interviewerActivityData.LoggedInToDialerState == (byte)LoginState.LOGGING_OUT;

            if (!isUsingDialer)
            {
                return result;
            }

            result.CanMonitorAudio = true;

            var existingAudioSession = await _audioMonitoringQueries.GetAudioMonitoringSession(companyId, interviewerId);
            if (existingAudioSession != null && !String.IsNullOrEmpty(existingAudioSession.SessionID))
            {
                result.TelephoneNumber = existingAudioSession.TelephoneNumber;
                result.IsMonitoringAudio = true;
                result.MonitorMode = existingAudioSession.MonitorMode;

                if (interviewerActivityData.DialingMode != (int)DialMode.Manual)
                {
                    var dialerFeatures = (await _supervisorServiceFactory.Create(companyId)
                        .GetDialerSupportedFeaturesAsync(interviewerActivityData.DialerId)).GetDialerSupportedFeaturesResult;
                    result.IsCoachingModeAllowed = _monitoringSettingsProvider.AllowCoachingMode(companyId) && (dialerFeatures.IsCoachingSupported ?? false);
                    result.IsBargingModeAllowed = _monitoringSettingsProvider.AllowBargingMode(companyId) && (dialerFeatures.IsBargingSupported ?? false);
                }
            }

            return result;
        }

        public async Task<bool> DoesAudioSessionExist(int companyId, int interviewerId)
        {
            var existingAudioSession = await _audioMonitoringQueries.GetAudioMonitoringSession(companyId, interviewerId);
            return existingAudioSession != null && !String.IsNullOrEmpty(existingAudioSession.SessionID);
        }
    }
}
