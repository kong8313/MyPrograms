using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface IAsyncOperations
    {
        [Get("/asyncoperations/{operationId}")]
        Task<BvAsyncOperationQueue> GetAsyncOperation(int operationId);
    }
}
