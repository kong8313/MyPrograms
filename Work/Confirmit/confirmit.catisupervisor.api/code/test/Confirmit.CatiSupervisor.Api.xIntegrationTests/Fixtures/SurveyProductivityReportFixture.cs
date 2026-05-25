using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;

public class SurveyProductivityReportFixture : FixtureImp
{
    public ISurveyProductivityReport ReportService { get; set; }

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        using (var scope = CreateScope())
        {
            ReportService = scope.GetService<ISurveyProductivityReport>();
        }
    }

    protected override void AddLocalServices(IServiceCollection services)
    {
        base.AddLocalServices(services);

        services.AddConfirmitClient<ISurveyProductivityReport>(BaseUri, false);
    }
    
    public async Task<IUserContext> CreateUserContextWithReportsAndCallCentersPermissions(TestContext context)
    {
        return await CreateUserAsync([SystemPermissions.SystemCatiSuperviseReports, SystemPermissions.SystemCatiSuperviseCallCenter], context, false);
    }
    
    public async Task<IUserContext> CreateUserContextWithReportsPermission(TestContext context)
    {
        return await CreateUserAsync([SystemPermissions.SystemCatiSuperviseReports], context, false);
    }
}