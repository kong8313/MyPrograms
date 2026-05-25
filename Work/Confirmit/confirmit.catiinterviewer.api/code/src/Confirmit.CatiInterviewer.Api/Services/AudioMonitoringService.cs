using Confirmit.CatiInterviewer.Api.DAL;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Services.Retry;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class AudioMonitoringService : IAudioMonitoringService
    {
        private readonly IAudioMonitoringQueries _audioMonitoringQueries;
        private readonly IMultimodeServiceFactory _multimodeServiceFactory;
        private readonly WebServiceRetryCaller _retryCaller;

        public AudioMonitoringService(IAudioMonitoringQueries audioMonitoringQueries,
            IMultimodeServiceFactory multimodeServiceFactory, WebServiceRetryCaller retryCaller)
        {
            _audioMonitoringQueries = audioMonitoringQueries;
            _multimodeServiceFactory = multimodeServiceFactory;
            _retryCaller = retryCaller;
        }

        public async Task StopAudioMonitoring(int companyId, string supervisorName, int interviewerId)
        {
            var supervisorService = _multimodeServiceFactory.CreateSupervisorService(companyId);
            await _retryCaller.CallAsync(
                async () => await supervisorService.StopMonitorAsync(supervisorName, interviewerId),
                nameof(supervisorService.StopMonitorAsync));
        }

        public async Task<bool> DoesAudioSessionExist(int companyId, int interviewerId)
        {
            var existingAudioSessionId = await _audioMonitoringQueries.GetAudioMonitoringSessionId(companyId, interviewerId);
            return !String.IsNullOrEmpty(existingAudioSessionId);
        }
    }
}
