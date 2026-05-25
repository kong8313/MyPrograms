using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using Microsoft.EntityFrameworkCore;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;

public class HubQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public HubQueries(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }
    
    public async Task<BvHubDataChangeTracking> GetCatiHubWithSynchronization(int companyId, int hubId)
    {
        var query = @"SELECT HubId, LastPublishedCatiChangeTrackingVersion, LastPublishedSessionsChangeTrackingVersion, LastPublishedTime, ShouldSyncSessions, ShouldSyncBreaks, CallHistorySyncType 
            FROM [BvHubDataChangeTracking] WHERE HubId = @HubId";

        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        return await connection.QueryFirstOrDefaultAsync<BvHubDataChangeTracking>(query, new { HubId = hubId });
    }
    
    public async Task<List<BvHubDataChangeTracking>> GetCatiHubsWithSynchronization(int companyId)
    {
        var query = @"SELECT HubId, LastPublishedCatiChangeTrackingVersion, LastPublishedSessionsChangeTrackingVersion, LastPublishedTime, ShouldSyncSessions, ShouldSyncBreaks, CallHistorySyncType, ForceSyncSessions, ForceSyncBreaks, ForceSyncCallHistory
            FROM [BvHubDataChangeTracking]";

        using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            return (await connection.QueryAsync<BvHubDataChangeTracking>(query)).ToList();
        }
    }
    
    public async Task AddHubForCatiDataSynchronization(int companyId, HubSynchronizationDto hubSynchronizationDto)
    {
        using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            var query = @"INSERT INTO [BvHubDataChangeTracking]
                        (HubId, LastPublishedCatiChangeTrackingVersion, LastPublishedSessionsChangeTrackingVersion, LastPublishedTime, ShouldSyncSessions, ShouldSyncBreaks, CallHistorySyncType, ForceSyncSessions, ForceSyncBreaks, ForceSyncCallHistory) 
                        VALUES (@HubId, 0, 0, '1970-01-01 00:00:00', @ShouldSyncSessions, @ShouldSyncBreaks, @CallHistorySyncType, 1, 1, 1);";

            await connection.ExecuteScalarAsync<int>(query, new
            {
                HubId = hubSynchronizationDto.HubId, 
                ShouldSyncSessions = hubSynchronizationDto.ShouldSyncSessions,
                ShouldSyncBreaks = hubSynchronizationDto.ShouldSyncBreaks,
                CallHistorySyncType = hubSynchronizationDto.CallHistorySyncType
            });
        }
    }
    
    public async Task<int> UpdateHubSynchronizationSettings(int companyId, int hubId, HubSynchronizationDto hubSynchronizationDto)
    {
        using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            var query = @"UPDATE [BvHubDataChangeTracking]
                        SET 
                            ShouldSyncSessions = @ShouldSyncSessions,
                            ShouldSyncBreaks = @ShouldSyncBreaks,
                            CallHistorySyncType = @CallHistorySyncType,
                            ForceSyncSessions = 
                            CASE 
                                WHEN ShouldSyncSessions = @ShouldSyncSessions THEN ForceSyncSessions
                                ELSE 1
                            END,
                            ForceSyncBreaks = 
                            CASE 
                                WHEN ShouldSyncBreaks = @ShouldSyncBreaks THEN ForceSyncBreaks
                                ELSE 1
                            END,
                            ForceSyncCallHistory = 
                            CASE 
                                WHEN CallHistorySyncType = @CallHistorySyncType THEN ForceSyncCallHistory
                                ELSE 1
                            END
                        WHERE HubId = @HubId";

            return await connection.ExecuteAsync(query, new
            {
                HubId = hubId,
                ShouldSyncSessions = hubSynchronizationDto.ShouldSyncSessions,
                ShouldSyncBreaks = hubSynchronizationDto.ShouldSyncBreaks,
                CallHistorySyncType = hubSynchronizationDto.CallHistorySyncType
            });
        }
    }
    
    public async Task<int> RemoveHubFromSynchronization(int companyId, int hubId)
    {
        using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            var query = "DELETE FROM [BvHubDataChangeTracking] WHERE HubId = @HubId";

            return await connection.ExecuteAsync(query, new
            {
                HubId = hubId,
            });
        }
    }
}