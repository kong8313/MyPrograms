using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.CallManagement;

public class SampleStatusSummaryQueries
{
    private readonly ISqlConnectionProvider _connectionProvider;

    public SampleStatusSummaryQueries(ISqlConnectionProvider connectionProvider)
    {
        _connectionProvider = connectionProvider;
    }

    public async Task<IEnumerable<SampleStatusSummaryItem>> GetStatusSummaryQueries(int companyId, int surveyId, string selectQuery)
    {
        using (var con = _connectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            var sql = $@"
            {SqlHints.Recompile}
            SELECT
                allInterviews.TransientState AS Id,
                allInterviews.StateName AS Name,
                count( allInterviews.TransientState ) AS Count,
                sum( CASE WHEN call.CallState = 1 THEN 1 ELSE 0 END ) AS DisabledByQuotaCalls,
                sum( CASE WHEN call.CallState = 2 THEN 1 ELSE 0 END ) AS EnabledCalls,
                sum( CASE WHEN call.CallState > 0 THEN 1 ELSE 0 END ) AS ScheduledCalls,
                sum( CASE WHEN call.CallState = 3 THEN 1 ELSE 0 END ) AS DisabledCalls
            FROM ({selectQuery}) AS allInterviews
            LEFT JOIN BvSvySchedule call 
                ON call.SurveySID = @SurveySID AND call.InterviewId = allInterviews.ID
            GROUP BY 
                allInterviews.TransientState, allInterviews.StateName
            ORDER BY 
                allInterviews.TransientState";

            return await con.QueryAsync<SampleStatusSummaryItem>(sql, commandType: CommandType.Text, param: new { SurveySID = surveyId });
        }
    }
}