using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;

public class GlobalSearchFixture : FixtureImp
{
    public IGlobalSearch GlobalSearchService { get; set; }

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        using (var scope = CreateScope())
        {
            GlobalSearchService = scope.GetService<IGlobalSearch>();
        }
    }
    
    protected override void AddLocalServices(IServiceCollection services)
    {
        base.AddLocalServices(services);

        services.AddConfirmitClient<IGlobalSearch>(BaseUri, false);
    }
}