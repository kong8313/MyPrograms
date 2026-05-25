using System;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class SystemSettingsFixture: FixtureImp
    {
        public IAdmin AdminService { get; set; }
        public IUserContext CatiAdministrateContextInTestCompany { get; set; }

        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            CatiAdministrateContextInTestCompany = await CreateUserAsync([SystemPermissions.SystemCatiAdministrate]);

            using (var scope = CreateScope())
            {
                AdminService = scope.GetService<IAdmin>();
            }
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<IAdmin>(BaseUri, false);
        }

        public IServiceScope CreateScopeForCatiAdministrateContext()
        {
            return CreateScope(CatiAdministrateContextInTestCompany);
        }
    }
}
