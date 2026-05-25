using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Services.Monitoring;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public interface IMonitoringService
    {
        Task<StartMonitoringResult> StartMonitoring(int companyId, int interviewerId, string supervisorName,
            string telephoneNumber = null);
        Task StopMonitoring(int companyId, int interviewerId, string monitoringSessionId);
        Task<MonitoringData> GetMonitoringData(int companyId, int interviewerId, string monitoringSessionId);
        Task EnableLiveMonitoring(int companyId, int interviewerId, string projectId);
    }
}