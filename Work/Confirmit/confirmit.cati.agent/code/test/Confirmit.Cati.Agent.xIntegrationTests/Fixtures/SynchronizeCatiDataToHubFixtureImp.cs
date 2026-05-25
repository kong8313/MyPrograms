using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Services;
using Confirmit.Cati.Agent.xIntegrationTests.Clients;
using Confirmit.HorizonsCore.Sdk.Models.Hub;
using Confirmit.NetCore.IntegrationTestFramework.Clients.Hubs;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Dapper;

namespace Confirmit.Cati.Agent.xIntegrationTests.Fixtures;

public class SynchronizeCatiDataToHubFixtureImp : FixtureImp
{
    public HubProperties Hub;
    
    public override async Task InitializeAsync()
    {
        await base.InitializeAsync();

        using (var scope = CreateScope(await CreateAdminUserAsync()))
        {
            var smartHubClient = scope.GetService<IHubsClient>(); 
            Hub = await smartHubClient.CreateHub("CATI Data in Hub Test");
            
            var catiSupervisorClient = scope.GetService<ISupervisorHubClient>();
            await catiSupervisorClient.AddHubForCatiDataSynchronization(new HubSynchronizationDto()
            {
                HubId = Hub.Id,
                ShouldSyncSessions = true,
                ShouldSyncBreaks = true,
                CallHistorySyncType = CallHistorySyncType.All,
            });

        }
    }
    
    public async Task CleanupAsync()
    {
        using (var scope = CreateScope(await CreateAdminUserAsync()))
        {
            var catiSupervisorClient = scope.GetService<ISupervisorHubClient>(); 
            await catiSupervisorClient.RemoveHubFromSynchronization(Hub.Id);
            var hubClient = scope.GetService<IHubClient>(); 
            await hubClient.DeleteHub(Hub.Id);
        }
    }
    
    public async Task<int> GetExecutedBackgroundTask(int secondsToWaitForTasks)
    {
        var sql = $@"SELECT COUNT(*) 
                    FROM CatiManagementActivity 
                    WHERE CompanyId = @CompanyId 
                    AND StartTime > DATEADD(SECOND, -{secondsToWaitForTasks}, GETUTCDATE())
                    AND EventTypeName = 'HubSynchronizationEvent'";
        
        await using var connection = new SqlConnectionProvider().GetConfirmlogConnection();

        var result = await connection.QuerySingleAsync<int>(sql, new { Hub.CompanyId });

        return result;
    }
    
    public async Task<int> GetSyncedHubData(int secondsToWaitForTasks)
    {
        var sql = $@"SELECT COUNT(*) 
                    FROM [BvHubDataChangeTracking] 
                    WHERE LastPublishedTime > DATEADD(SECOND, -{secondsToWaitForTasks}, GETUTCDATE())
                    AND HubId = @HubId";
        
        await using var connection = new SqlConnectionProvider().GetConnectionForSpecificCompany(Hub.CompanyId);

        var result = await connection.QuerySingleAsync<int>(sql, new { HubId = Hub.Id });

        return result;
    }
}