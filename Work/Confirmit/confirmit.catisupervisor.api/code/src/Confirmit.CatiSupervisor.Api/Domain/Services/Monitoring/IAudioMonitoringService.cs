using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring;
using MultimodeSupervisorService;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Monitoring
{
    public interface IAudioMonitoringService
    {
        Task StartAudioMonitoring(int companyId, string supervisorName, int interviewerId, string telephoneNumber);
        Task StopAudioMonitoring(int companyId, string supervisorName, int interviewerId);
        Task SetAudioMonitoringMode(int companyId, string supervisorName, int interviewerId, MonitorMode monitorMode);
        Task<AudioMonitoringStatus> GetAudioMonitoringStatus(int companyId, int interviewerId);
        Task<bool> DoesAudioSessionExist(int companyId, int interviewerId);
    }
}
