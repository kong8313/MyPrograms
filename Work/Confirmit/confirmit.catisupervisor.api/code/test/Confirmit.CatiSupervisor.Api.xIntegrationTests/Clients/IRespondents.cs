using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface IRespondents
    {
        [Get("/surveys/{projectId}/respondents/synchronization")]
        Task<HttpResponseMessage> GetSynchronizationStatus(string projectId);

        [Post("/surveys/{projectId}/respondents/synchronization")]
        Task<HttpResponseMessage> SynchronizeRespondents(string projectId);
    }
}
