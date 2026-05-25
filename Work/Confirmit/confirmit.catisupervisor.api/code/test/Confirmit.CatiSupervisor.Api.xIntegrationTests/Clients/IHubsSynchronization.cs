using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Microsoft.AspNetCore.Mvc;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

public interface IHubsSynchronization
{
    [Get("/hubssynchronization")]
    Task<HttpResponseMessage> GetHubsWithSynchronization([AliasAs("$top")] int top, [AliasAs("$skip")] int skip, [AliasAs("$orderby")] string orderby, [AliasAs("$filter")] string filter);
    
    [Get("/hubssynchronization/notsynced")]
    Task<HttpResponseMessage> GetHubsWithoutSynchronization(string searchText);

    [Post("/hubssynchronization")]
    Task<ApiResponse<int>> AddHubForCatiDataSynchronization([FromBody] HubSynchronizationDto hubSynchronizationDto);
    
    [Patch("/hubssynchronization/{hubId}")]
    Task<ApiResponse<int>> ChangeHubSynchronizationSettings(int hubId, [FromBody] HubSynchronizationDto hubSynchronizationDto);

    [Delete("/hubssynchronization/{hubId}")]
    Task<ApiResponse<int>> RemoveHubFromSynchronization(int hubId);
}