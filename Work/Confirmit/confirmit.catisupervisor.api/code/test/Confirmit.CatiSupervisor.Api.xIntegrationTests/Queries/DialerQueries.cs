using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using DialerCommon;
using Newtonsoft.Json;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;

public class DialerQueries
{
    private readonly SqlConnectionProvider _sqlConnectionProvider = new();

    public async Task UpdateSupportedFeatures(int companyId, int dialerId, DialerFeatures features)
    {
        var sql = "update BvDialers set Features = @features where Id = @dialerId";

        using var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        await conn.ExecuteAsync(sql, new { dialerId, features = JsonConvert.SerializeObject(features) });
    }
}