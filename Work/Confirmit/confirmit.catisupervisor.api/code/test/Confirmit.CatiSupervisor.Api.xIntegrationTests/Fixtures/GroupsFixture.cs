using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;

public class GroupsFixture : FixtureImp
{
    public IGroups GroupsService { get; set; }

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        using (var scope = CreateScope())
        {
            GroupsService = scope.GetService<IGroups>();
        }
    }

    protected override void AddLocalServices(IServiceCollection services)
    {
        base.AddLocalServices(services);

        services.AddConfirmitClient<IGroups>(BaseUri, false);
    }

    public async Task<IUserContext> CreateUserContextWithCatiSuperviseInterviewersPermission(TestContext context)
    {
        return await CreateUserAsync([SystemPermissions.SystemCatiSuperviseInterviewers], context, false);
    }
}