using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Cati.TestFramework;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class CallHistoryFixture : FixtureImp
    {
        public ICallHistory CallHistoryService { get; private set; }

        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope())
            {
                CallHistoryService = scope.GetService<ICallHistory>();
            }
        }

        public async Task<IUserContext> CreateUserContextWithCatiAdministratePermission(TestContext context)
        {
            return await CreateUserAsync([SystemPermissions.SystemCatiAdministrate], context, false);
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<ICallHistory>(BaseUri, false);
        }

    }
}
