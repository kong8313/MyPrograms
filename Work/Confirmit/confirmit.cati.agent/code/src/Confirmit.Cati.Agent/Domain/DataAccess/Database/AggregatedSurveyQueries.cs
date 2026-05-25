using System.Threading.Tasks;
using Confirmit.Cati.Agent.Common;
using Confirmit.Cati.Agent.Domain.Models.Database;
using Confirmit.Cati.Agent.Domain.Services;
using Dapper;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database;

public class AggregatedSurveyQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public AggregatedSurveyQueries(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }

    [NotNull]
    public async Task<BvAggregateSurveyAlertStatusEntity> GetBySurveyId(int companyId, int surveyId)
    {
        var query = "SELECT * FROM [BvAggregateSurveyAlertStatus] WHERE [SID] = @SurveyId";

        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        return await connection.QuerySingleAsync<BvAggregateSurveyAlertStatusEntity>(query, new { SurveyId = surveyId });
    }
}