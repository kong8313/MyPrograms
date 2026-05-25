using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures;

public class InterviewerSearchableFieldsFixture : FixtureImp
{
    public IInterviewerSearchableFields InterviewerSearchableFieldsService { get; set; }

    public override async ValueTask InitializeAsync()
    {
        await base.InitializeAsync();

        using (var scope = CreateScope())
        {
            InterviewerSearchableFieldsService = scope.GetService<IInterviewerSearchableFields>();
        }
    }

    protected override void AddLocalServices(IServiceCollection services)
    {
        base.AddLocalServices(services);

        services.AddConfirmitClient<IInterviewerSearchableFields>(BaseUri, false);
    }

    public async Task<IUserContext> CreateUserContextWithSystemCatiSuperviseSurveys(TestContext context)
    {
        return await CreateUserAsync([SystemPermissions.SystemCatiSuperviseSurveys], context, false);
    }
}