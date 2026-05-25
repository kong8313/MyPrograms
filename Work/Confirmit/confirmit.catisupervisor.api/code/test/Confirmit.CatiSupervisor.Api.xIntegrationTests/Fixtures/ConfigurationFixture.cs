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
    public class ConfigurationFixture : FixtureImp
    {
        public IConfiguration ConfigurationService { get; set; }

        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope())
            {
                ConfigurationService = scope.GetService<IConfiguration>();
            }
        }
        
        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<IConfiguration>(BaseUri, false);
        }

        public async Task ChangeHidePiiValueForDefaultCallCenter(int companyId, bool value)
        {
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var hidePii = value ? 1 : 0;
            await connection.ExecuteAsync($"UPDATE [BvCallCenter] SET [HidePii]={hidePii} WHERE [Name]='Default'", commandType: System.Data.CommandType.Text);
        }
    }
}
