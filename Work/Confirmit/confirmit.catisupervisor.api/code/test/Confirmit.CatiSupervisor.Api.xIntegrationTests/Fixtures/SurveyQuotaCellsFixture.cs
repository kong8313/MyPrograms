using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;

public class SurveyQuotaCellsFixture : FixtureImp
{
    public ISurveyQuotaCells SurveyQuotaCells;
    public ISurveyQuotas QuotasService { get; set; }
    
    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        using (var scope = CreateScope())
        {
            SurveyQuotaCells = scope.GetService<ISurveyQuotaCells>();
            QuotasService = scope.GetService<ISurveyQuotas>();
        }
    }

    protected override void AddLocalServices(IServiceCollection services)
    {
        base.AddLocalServices(services);

        services.AddConfirmitClient<ISurveyQuotaCells>(BaseUri, false);
        services.AddConfirmitClient<ISurveyQuotas>(BaseUri, false);
    }
    
    public async Task<IUserContext> CreateUserContextWithSystemCatiSuperviseSurveys(TestContext context)
    {
        return await CreateUserAsync([SystemPermissions.SystemCatiSuperviseSurveys], context, false);
    }
}