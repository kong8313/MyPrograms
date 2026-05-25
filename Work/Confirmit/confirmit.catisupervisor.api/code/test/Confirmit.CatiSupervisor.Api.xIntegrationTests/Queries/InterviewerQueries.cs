using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.NetCore.Cati.Framework.Common;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;

public class InterviewerQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public InterviewerQueries()
    {
        _sqlConnectionProvider = new SqlConnectionProvider();
    }

    public async Task AssignCallToInterviewer(int companyId, int personId, int surveyId, int interviewId)
    {
        var sql = "UPDATE BvSvySchedule SET ExplicitSID = @personId, ExplicitType = @explicitType WHERE SurveySID = @surveyId AND InterviewID = @interviewId";
        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        var explicitType = (int)CallExplicitType.PersonOrPersonGroup;

        await connection.ExecuteAsync(sql, new { personId, surveyId, interviewId, explicitType });
    }

    public async Task UpdateInterviewerCallCenter(int companyId, int personId, int callCenterId)
    {
        var sql = "UPDATE BvPerson SET CallCenterID = @callCenterId WHERE SID = @personId";
        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        await connection.ExecuteAsync(sql, new { personId, callCenterId });
    }
    
    public async Task UpdateDisplayName(int companyId, int personId, string displayName)
    {
        var sql = "UPDATE BvPerson SET FullName = @displayName WHERE SID = @personId";
        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        await connection.ExecuteAsync(sql, new { personId, displayName });
    }
}