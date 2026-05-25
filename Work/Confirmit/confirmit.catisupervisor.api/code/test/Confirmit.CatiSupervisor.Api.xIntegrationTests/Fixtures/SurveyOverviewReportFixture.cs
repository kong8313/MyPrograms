using System;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Dapper;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;

public class SurveyOverviewReportFixture : FixtureImp
{
    public ISurveyOverviewReport ReportService { get; set; }

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        using (var scope = CreateScope())
        {
            ReportService = scope.GetService<ISurveyOverviewReport>();
        }
    }

    protected override void AddLocalServices(IServiceCollection services)
    {
        base.AddLocalServices(services);

        services.AddConfirmitClient<ISurveyOverviewReport>(BaseUri, false);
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