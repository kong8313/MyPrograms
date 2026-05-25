using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools
{
    public interface IRetryCaller
    {
        Task<HttpResponseMessage> CallAsync(Func<Task<HttpResponseMessage>> apiCall, string errorMessage);
    }
}
