using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Models.Database;
using Confirmit.Cati.Agent.Domain.Services;
using Dapper;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database;

public class SurveyQuotaCellQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public SurveyQuotaCellQueries(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }

    public async Task<BvSurveyQuotaCellEntity> TryGetById(int companyId, int surveyId, int quotaId, int cellId)
    {
        var query = "SELECT * FROM BvSurveyQuotaCell WHERE SurveyID = @surveyId and QuotaID = @quotaId and CellID = @cellId";
        
        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        return await connection.QuerySingleOrDefaultAsync<BvSurveyQuotaCellEntity>(query, new { surveyId, quotaId, cellId });
    }
}