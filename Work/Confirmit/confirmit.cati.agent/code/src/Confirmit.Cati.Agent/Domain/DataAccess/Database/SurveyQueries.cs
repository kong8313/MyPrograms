using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Common;
using Confirmit.Cati.Agent.Common.Exceptions;
using Confirmit.Cati.Agent.Domain.Models.Database;
using Confirmit.Cati.Agent.Domain.Services;
using Dapper;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database;

public class SurveyQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public SurveyQueries(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }

    [NotNull]
    public async Task<BvSurveyEntity> GetById(int companyId, int sid)
    {
        var survey = await TryGetById(companyId, sid);

        if (survey == null)
        {
            throw new SurveyNotFoundException(sid);
        }

        return survey;
    }

    [CanBeNull]
    public async Task<BvSurveyEntity> TryGetById(int companyId, int sid)
    {
        var query = "SELECT * FROM BvSurvey WHERE SID = @SurveyId";

        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        return await connection.QuerySingleOrDefaultAsync<BvSurveyEntity>(query, new { SurveyId = sid });
    }

    [NotNull]
    public async Task<BvSurveyEntity> GetByProjectId(int companyId, string projectId)
    {
        var survey = await TryGetByProjectId(companyId, projectId);

        if (survey == null)
        {
            throw new SurveyNotFoundException(projectId);
        }

        return survey;
    }

    [CanBeNull]
    public async Task<BvSurveyEntity> TryGetByProjectId(int companyId, string projectId)
    {
        var query = "SELECT * FROM BvSurvey WHERE Name = @Name";

        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        return await connection.QuerySingleOrDefaultAsync<BvSurveyEntity>(query, new { Name = projectId });
    }
    
    public async Task<IEnumerable<BvSurveyEntity>> GetAll(int companyId)
    {
        var query = "SELECT * FROM BvSurvey";

        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        return await connection.QueryAsync<BvSurveyEntity>(query);
    }
}