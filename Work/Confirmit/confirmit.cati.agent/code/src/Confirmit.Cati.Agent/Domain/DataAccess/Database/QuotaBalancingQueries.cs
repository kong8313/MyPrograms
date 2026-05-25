using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Models.Database;
using Confirmit.Cati.Agent.Domain.Services;
using Confirmit.NetCore.Cati.Framework.Common;
using Dapper;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database;

public class QuotaBalancingQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public QuotaBalancingQueries(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }
   
    public async Task<List<BvQuotaBalancingEntity>> GetAllBalancingQuotas(int companyId)
    {
        var query = $"SELECT * FROM [BvQuotaBalancing] qb LEFT JOIN [BvSurvey] s ON qb.SurveyId = s.SID WHERE s.State = {(int)SurveyState.Open}";

        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        return (await connection.QueryAsync<BvQuotaBalancingEntity>(query)).ToList();
    }
}