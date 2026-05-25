using System;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Dapper;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class IvrConfigurationFixture : FixtureImp
    {
        protected override CatiTestCompany TestCompany => CatiTestCompany.WithDialer;
        public IConfiguration ConfigurationService { get; set; }

        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope())
            {
                ConfigurationService = scope.GetService<IConfiguration>();
            }
        }

        public async Task<IUserContext> GetSupervisorApiReadContext()
        {
            const string supervisorApiScopes = "catisupervisor api.catisupervisor.read";
            return await GetTrustedSubsystemContextAsync(supervisorApiScopes);
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<IConfiguration>(BaseUri, false);
        }
    }
}