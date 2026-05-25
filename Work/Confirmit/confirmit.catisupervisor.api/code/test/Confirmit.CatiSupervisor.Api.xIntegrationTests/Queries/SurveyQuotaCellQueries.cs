using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;

public class SurveyQuotaCellQueries
{
    protected ISqlConnectionProvider _sqlConnectionProvider { get; set; }

    public SurveyQuotaCellQueries()
    {
        _sqlConnectionProvider = new SqlConnectionProvider();
    }

    public async Task UpdateQuotaCellsInSurveyDatabase(string projectId, List<QuotaCellsCountersStates> quotaStates)
    {
        await using var connection = _sqlConnectionProvider.GetSurveyConnection(projectId);
        var schemaName = _sqlConnectionProvider.GetSchema(projectId);

        foreach (var quotaState in quotaStates)
        {
            foreach (var cell in quotaState.CellsCountersStates)
            {
                var query = ($@"
                        UPDATE [{schemaName}].[quota_{quotaState.QuotaId}] SET 
                        [counter] = {cell.ActualCounters.Counter}, 
                        [limit] = {cell.ActualCounters.Limit}, 
                        [live_counter] = {cell.ActualCounters.LiveCounter}, 
                        [live_limit] = {cell.ActualCounters.LiveLimit} 
                        WHERE [quotaid] = {cell.CellId}");

                await connection.QueryAsync(query);
            }
        }
    }

    public async Task UpdateQuotaCellsLiveCounterInSurveyDatabase(string projectId, int quotaId, int cellId, int liveCounter)
    {
        await using var connection = _sqlConnectionProvider.GetSurveyConnection(projectId);
        var schemaName = _sqlConnectionProvider.GetSchema(projectId);

        var query = ($@"
                UPDATE [{schemaName}].[quota_{quotaId}] SET 
                [live_counter] = {liveCounter}
                WHERE [quotaid] = {cellId}");

        await connection.QueryAsync(query);
    }
}