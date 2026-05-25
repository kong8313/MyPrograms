using MultimodeSupervisorService;
using Refit;
using System.Net.Http;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface IAudioMonitoring
    {

        [Get("/interviewers/{interviewerId}/audiomonitoring")]
        Task<HttpResponseMessage> GetMonitoringStatus(int interviewerId);

        [Delete("/interviewers/{interviewerId}/audiomonitoring")]
        Task<HttpResponseMessage> StopAudioMonitoring(int interviewerId);

        [Post("/interviewers/{interviewerId}/audiomonitoring/mode")]
        Task<HttpResponseMessage> SetMonitoringMode(int interviewerId, MonitorMode mode);

        [Post("/interviewers/{interviewerId}/audiomonitoring")]
        Task<HttpResponseMessage> StartAudioMonitoring(int interviewerId, string telephoneNumber);
    }
}
