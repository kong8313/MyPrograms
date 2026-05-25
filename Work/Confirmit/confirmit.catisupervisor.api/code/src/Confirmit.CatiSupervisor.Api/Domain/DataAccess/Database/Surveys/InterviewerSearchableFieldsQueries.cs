using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;

public class InterviewerSearchableFieldsQueries
{
    private readonly CatiDatabaseContext _catiDatabaseContext;
    private readonly ISqlConnectionProvider _connectionProvider;

    public InterviewerSearchableFieldsQueries(CatiDatabaseContext catiDatabaseContext, ISqlConnectionProvider connectionProvider)
    {
        _catiDatabaseContext = catiDatabaseContext;
        _connectionProvider = connectionProvider;
    }

    public async Task<List<BvSearchableFieldsOrdered>> GetBySurveyId(int surveyId)
    {
        return await _catiDatabaseContext.BvSearchableFieldsOrdered
            .Where(x => x.SurveyId == surveyId)
            .OrderBy(x=>x.OrderNumber)
            .ToListAsync();
    }
    
    public async Task Update(int companyId, int surveySid, InterviewerSearchableFieldForSelectionUpdateModel[] fields)
    {
        const string query = @"
        UPDATE [BvSearchableFieldsOrdered] 
        SET [IsEnabled] = @IsEnabled, [OrderNumber] = @OrderNumber 
        WHERE [SurveyId] = @SurveyId AND [FieldName] = @FieldName;";

        await using var conn = _connectionProvider.GetConnectionForSpecificCompany(companyId);
    
        foreach (var parameters in fields.Select(field => new
                 {
                     IsEnabled = field.IsSelected ? 1 : 0,
                     field.OrderNumber,
                     SurveyId = surveySid,
                     FieldName = field.Name
                 }))
        {
            await conn.ExecuteAsync(query, parameters);
        }
    }
}