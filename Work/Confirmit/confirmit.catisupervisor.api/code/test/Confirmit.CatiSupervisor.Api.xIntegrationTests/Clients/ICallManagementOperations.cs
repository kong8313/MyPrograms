using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface ICallManagementOperationsClient
    {
        [Post("/callmanagement/{projectId}/operations/edit/selected")]
        Task<BvAsyncOperationQueue> EditSelectedCalls(
            string projectId,
            [Body] EditSelectedCallsParameters parameters);

        [Post("/callmanagement/{projectId}/operations/edit/filtered")]
        Task<BvAsyncOperationQueue> EditFilteredCalls(
            string projectId,
            [Body] CallProperties callProperties,
            [AliasAs("$filter")] string filter = null);
    }
}