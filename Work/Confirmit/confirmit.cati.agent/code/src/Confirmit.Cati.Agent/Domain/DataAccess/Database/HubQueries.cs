using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Models.Database;
using Confirmit.Cati.Agent.Domain.Services;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database;

public class HubQueries
{
    private readonly string _querySelect = "SELECT HubId, LastPublishedCatiChangeTrackingVersion, LastPublishedSessionsChangeTrackingVersion, LastPublishedTime, ShouldSyncSessions, ShouldSyncBreaks, CallHistorySyncType, ForceSyncSessions, ForceSyncBreaks, ForceSyncCallHistory FROM [BvHubDataChangeTracking] ";
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public HubQueries(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }
    
    public async Task<IEnumerable<BvHubDataChangeTracking>> GetCatiHubsForSynchronization(int companyId, long sessionHistoryChangeTrackingVersion, double sleepPeriodMinutes)
    {
        var query = $@"{_querySelect}
            WHERE DATEDIFF(MINUTE, LastPublishedTime, GETUTCDATE()) >= @SleepPeriod 
                AND  ((ShouldSyncBreaks != 0 OR CallHistorySyncType != 0) AND LastPublishedCatiChangeTrackingVersion < (SELECT CHANGE_TRACKING_CURRENT_VERSION()) 
                OR (ShouldSyncSessions != 0 AND LastPublishedSessionsChangeTrackingVersion < @SessionHistoryChangeTrackingVersion)
                OR (ForceSyncSessions != 0 OR ForceSyncBreaks != 0 OR ForceSyncCallHistory != 0))";

        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        return await connection.QueryAsync<BvHubDataChangeTracking>(query, new { CompanyId = companyId, SleepPeriod = sleepPeriodMinutes, SessionHistoryChangeTrackingVersion = sessionHistoryChangeTrackingVersion });
    }

    public async Task<(bool IsChangeTrackingEnabled, long Version)> GetLatestChangeTrackingVersionInCompany(int companyId)
    {
        try 
        {
            const string query = @"
            SELECT TOP (1) ct.SYS_CHANGE_VERSION
            FROM CHANGETABLE(CHANGES dbo.CatiInterviewerSessionHistory, 0) AS ct
            INNER JOIN dbo.CatiInterviewerSessionHistory AS t
                ON t.SessionId = ct.SessionId
            WHERE t.CompanyId = @CompanyId
            ORDER BY ct.SYS_CHANGE_VERSION DESC";
        
            await using var connection = _sqlConnectionProvider.GetConfirmlogConnection();
            var version = await connection.QueryFirstOrDefaultAsync<long?>(query, new { CompanyId = companyId }) ?? 0;
            
            return (true, version);
        }
        catch (SqlException ex)
        {
            // Change tracking is not enabled on table
            if (ex.Number == 22105)
            {
                return (false, 0);
            }
            
            throw;
        }
    }
}