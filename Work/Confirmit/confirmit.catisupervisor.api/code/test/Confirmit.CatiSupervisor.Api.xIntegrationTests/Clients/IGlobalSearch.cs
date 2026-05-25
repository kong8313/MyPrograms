using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Models;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface IGlobalSearch
{
    /// <summary>
    /// Performs a global search across surveys, interviewers, groups, scheduling scripts, and extended statuses
    /// </summary>
    /// <param name="searchText">Search query (minimum 2 characters)</param>
    /// <returns>Search results grouped by type</returns>
    [Get("/globalsearch")]
    Task<ApiResponse<GlobalSearchResultsDto>> SearchAsync(
        [AliasAs("searchText")] string searchText);
}