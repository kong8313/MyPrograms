using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.NetCore.Rest.Resource;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface IGroups
{
    [Get("/groups")]
    Task<IEnumerable<PersonGroupInfo>> GetGroupsWithOdata(
        [AliasAs("$top")] int top, 
        [AliasAs("$skip")] int skip, 
        [AliasAs("$orderby")] string orderby, 
        [AliasAs("$filter")] string filter);

    [Post("/groups")]
    Task<int> AddGroup([Body] PersonGroup group);
}