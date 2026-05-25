using System;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class TimezoneFixture : FixtureImp
    {
        public ITimezoneService TimezoneService { get; set; }

        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope())
            {
                TimezoneService = scope.GetService<ITimezoneService>();
            }
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<ITimezoneService>(BaseUri, false);
        }

    }

}
