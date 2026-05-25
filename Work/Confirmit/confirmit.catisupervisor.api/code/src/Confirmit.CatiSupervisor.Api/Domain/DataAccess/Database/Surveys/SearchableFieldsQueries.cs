using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;

public class SearchableFieldsQueries
{
    private readonly CatiDatabaseContext _catiDatabaseContext;
    private readonly ISqlConnectionProvider _connectionProvider;

    public SearchableFieldsQueries(CatiDatabaseContext catiDatabaseContext, ISqlConnectionProvider connectionProvider)
    {
        _catiDatabaseContext = catiDatabaseContext;
        _connectionProvider = connectionProvider;
    }

    public async Task<List<BvSearchableFields>> GetBySurveyId(int surveyId)
    {
        return await _catiDatabaseContext.BvSearchableFields.Where(x => x.SurveyId == surveyId).ToListAsync();
    }

    public async Task DeleteBySurveyId(int companyId, int surveyId)
    {
        using var conn = _connectionProvider.GetConnectionForSpecificCompany(companyId);
        var sql = "DELETE FROM BvSearchableFields WHERE SurveyId = @SurveyId";
        await conn.ExecuteAsync(sql, new { SurveyId = surveyId });
    }

    public async Task Add(int companyId, BvSearchableFields field)
    {
        using var conn = _connectionProvider.GetConnectionForSpecificCompany(companyId);
        var sql = "INSERT INTO BvSearchableFields([SurveyId], [ColumnId], [TableId]) VALUES(@SurveyId, @ColumnId, @TableId)";
        await conn.ExecuteAsync(sql, new { SurveyId = field.SurveyId, ColumnId = field.ColumnId, TableId = field.TableId });
    }
}