using System.Net.Http;
using System.Threading.Tasks;
using Refit;

namespace Confirmit.Cati.Agent.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface IHubClient
{
    [Delete("/hubs/{hubId}")]
    Task<HttpResponseMessage> DeleteHub(int hubId);
}