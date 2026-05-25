using System.Net.Http;
using System.Threading.Tasks;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    public interface ISwagger
    {
        [Get("/swagger/index.html")]
        Task<HttpResponseMessage> Get();
        [Get("/swagger/doc/swagger.json")]
        Task<HttpResponseMessage> GetJson();
    }
}