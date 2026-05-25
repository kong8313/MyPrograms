using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class CallManagementViewsFixture : FixtureImp
    {
        public ICallManagementViews CallManagementViewsService { get; set; }

        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope())
            {
                CallManagementViewsService = scope.GetService<ICallManagementViews>();
            }
        }
        
        public async Task<IUserContext> CreateUserContextWithSystemCatiSuperviseSurveys(TestContext context)
        {
            return await CreateUserAsync([SystemPermissions.SystemCatiSuperviseSurveys], context, false);
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<ICallManagementViews>(BaseUri, false);
        }
    }
}
