using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;

public class HubsSyncFixture : FixtureImp
{
    public IHubsSynchronization HubSynchronizationService { get; set; }
    public IUserContext CatiAdministrateContextInTestCompany { get; set; }

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        CatiAdministrateContextInTestCompany = await CreateUserAsync([SystemPermissions.SystemCatiAdministrate]);
        using (var scope = CreateScope())
        {
            HubSynchronizationService = scope.GetService<IHubsSynchronization>();
        }
    }

    protected override void AddLocalServices(IServiceCollection services)
    {
        base.AddLocalServices(services);

        services.AddConfirmitClient<IHubsSynchronization>(BaseUri, false);
    }
    

    public IServiceScope CreateScopeForCatiAdministrateContext()
    {
        return CreateScope(CatiAdministrateContextInTestCompany);
    }
    
    public override async ValueTask DisposeAsync()
    {
        await CleanUpSyncedHubs(TestCompanyId);
        base.DisposeAsync();
    }
    
    private async Task CleanUpSyncedHubs(int companyId)
    {
        // Revert when CATI-5168 is release
        //await using var connection = new SqlConnection(DbLib.GetCatiConnectInfo(companyId).GetConnectString());

        //var query = "DELETE FROM [BvHubDataChangeTracking]";
        //await connection.ExecuteAsync(query);
    }
}