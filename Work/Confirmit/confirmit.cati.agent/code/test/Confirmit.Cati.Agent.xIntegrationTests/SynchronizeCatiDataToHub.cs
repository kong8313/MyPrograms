using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.BackgroundTasks;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.Cati.Agent.Domain.Services;
using Confirmit.Cati.Agent.Infrastructure.Settings;
using Confirmit.Cati.Agent.xIntegrationTests.Fixtures;
using Confirmit.Cati.Agent.xIntegrationTests.Tools;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;
using Confirmit.NetCore.Identity.Sdk.Clients;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.NetCore.TaskSystem.Sdk;
using Microsoft.Extensions.Logging;
using Xunit;
using Xunit.Abstractions;

namespace Confirmit.Cati.Agent.xIntegrationTests;

public class SynchronizeCatiDataToHub : IntegrationTestBase<SynchronizeCatiDataToHubFixtureImp>, IClassFixture<SynchronizeCatiDataToHubFixtureImp>
{
    ISqlConnectionProvider _sqlConnectionProvider;
    private StubSystemSettingsCache _systemSettingsCache;
    CallHistoryHubSettingsProvider _callHistoryHubSettingsProvider;

    public SynchronizeCatiDataToHub(ITestOutputHelper outputHelper, SynchronizeCatiDataToHubFixtureImp fixture) : base(outputHelper, fixture)
    {
        _sqlConnectionProvider = GetService<ISqlConnectionProvider>();
        _systemSettingsCache = new StubSystemSettingsCache();
        _callHistoryHubSettingsProvider = new CallHistoryHubSettingsProvider(_systemSettingsCache);
    }
        
    [Fact]
    public async Task SyncSettingsEnabled_SyncProcessIsExecuted()
    {
        try
        {
            _systemSettingsCache.EnableHubIntegration = true;
            _systemSettingsCache.SyncEnabled = true;

            var trustedSubsystemContext = await Fixture.GetTrustedSubsystemContext();
            using (var scope = Fixture.CreateScope(trustedSubsystemContext))
            {
                var hubSynchronizationService = new HubSynchronizationService(
                    new HubQueries(_sqlConnectionProvider),
                    scope.GetService<ILogger<HubSynchronizationService>>(),
                    scope.GetService<IConfirmitTrustedClient>(),
                    _callHistoryHubSettingsProvider,
                    scope.GetService<ITaskManagementClient>(),
                    scope.GetService<IConfirmitTaskSystemClient>()
                );

                await new SmartHubSynchronizationBackgroundTask(Fixture.ServiceProvider, hubSynchronizationService,
                    _callHistoryHubSettingsProvider).DoDatabaseWork(Fixture.Hub.CompanyId, CancellationToken.None);

                var syncTaskExecuted = await Fixture.GetExecutedBackgroundTask(10);
                if (syncTaskExecuted <= 0)
                {
                    Assert.Fail($@"No tasks were started for company {Fixture.Hub.CompanyName}.");
                }

                await EnsureSyncIsFinished();
            }
        }
        finally
        {
            await Fixture.CleanupAsync();
        }
    }
    
    private async Task EnsureSyncIsFinished()
    {
        const int totalSecondsToWaitForTasks = 180;
        var deadline = DateTime.UtcNow.AddSeconds(totalSecondsToWaitForTasks);

        while (DateTime.UtcNow < deadline)
        {
            var syncedHub = await Fixture.GetSyncedHubData(totalSecondsToWaitForTasks);
            if (syncedHub > 0)
            {
                return;
            }
                
            await Task.Delay(TimeSpan.FromSeconds(5));
        }
            
        Assert.Fail($@"No hub({Fixture.Hub.Id}) was synced for company {Fixture.Hub.CompanyName} within {totalSecondsToWaitForTasks} seconds.");
    }
    
}