using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.NetCore.SurveyDesign.Sdk;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;

public class ProjectPermissionRequirementFixture : FixtureImp
{
    public ISurveys SurveysService { get; set; }


    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        using (var scope = CreateScope())
        {
            SurveysService = scope.GetService<ISurveys>();
        }
    }

    protected override void AddLocalServices(IServiceCollection services)
    {
        base.AddLocalServices(services);

        services.AddConfirmitClient<ISurveys>(BaseUri, false);
    }

    public async Task<IUserContext> CreatProsCatiAdministratorUser(string companyName)
    {
        using var scope = CreateScope(Admin);
        var client = scope.GetTestClient();

        var user = await client.CreateUserAsync(["Pros", "Normal"], [SystemPermissions.SystemCatiAdministrate], companyName, forceAddNormalRole: false);
        var userContext = await GetUserContextAsync(user);
        return userContext;
    }
    
    public async Task<IUserContext> CreatCatiAdministratorUser(string companyName)
    {
        using var scope = CreateScope(Admin);
        var client = scope.GetTestClient();

        var user = await client.CreateUserAsync(["Normal"], [SystemPermissions.SystemCatiAdministrate], companyName, forceAddNormalRole: false);
        var userContext = await GetUserContextAsync(user);
        return userContext;
    }
}