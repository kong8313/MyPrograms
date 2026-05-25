using System.Net.Http;
using System.Threading.Tasks;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface IMonitoring
    {
        [Post("/interviewers/{interviewerId}/monitoring")]
        Task<HttpResponseMessage> StartMonitoring(int interviewerId, int companyId, string supervisorName);

        [Delete("/interviewers/{interviewerId}/monitoring/{monitoringSessionId}")]
        Task<HttpResponseMessage> StopMonitoring(int interviewerId, string monitoringSessionId, int companyId);

        [Get("/interviewers/{interviewerId}/monitoring/{monitoringSessionId}")]
        Task<HttpResponseMessage> GetMonitoringData(int interviewerId, string monitoringSessionId, int companyId);
        
        [Post("/interviewers/{interviewerId}/monitoring/survey/{projectId}")]
        Task<HttpResponseMessage> EnableLiveMonitoring(int interviewerId, string projectId, int companyId);
    }
}
