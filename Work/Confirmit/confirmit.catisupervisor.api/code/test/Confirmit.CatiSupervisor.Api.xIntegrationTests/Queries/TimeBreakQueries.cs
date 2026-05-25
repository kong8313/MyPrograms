using System;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;

public class TimeBreakQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public TimeBreakQueries()
    {
        _sqlConnectionProvider = new SqlConnectionProvider();
    }

    public async Task AddTimeBreaksHistory(int companyId, int interviewerId, DateTime startTime, int? duration, int surveyId, int breakTypeId, string dialTypeId = "")
    {
        using (var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            var sql = $@"INSERT INTO BvTimeBreaksHistory (InterviewerId, StartTime, Duration, CallCenterId, SurveyId, BreakTypeId{(string.IsNullOrEmpty(dialTypeId) ? "" : ", [DialTypeId]")}) 
                VALUES (@InterviewerId, @StartTime, @Duration, 1, @SurveyId, @BreakTypeId{(string.IsNullOrEmpty(dialTypeId) ? "" : ", @DialTypeId")})";

            await conn.ExecuteAsync(sql, new {
                InterviewerId = interviewerId,
                StartTime = startTime,
                Duration = duration,
                SurveyId = surveyId,
                BreakTypeId = breakTypeId,
                DialTypeId = dialTypeId
            });
        }
    }
    
    public async Task<int> AddUnpaidBreakType(int companyId)
    {
        using (var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            var sql = @"
                INSERT INTO BvBreakType (Name, Description, IsPaid) 
                VALUES (@Name, @Description, 0);
                SELECT SCOPE_IDENTITY();";

            return await conn.ExecuteScalarAsync<int>(sql, new {
                Name = Guid.NewGuid().ToString(),
                Description = "test paid break type",
                IsPaid = false
            });
        }
    }
}