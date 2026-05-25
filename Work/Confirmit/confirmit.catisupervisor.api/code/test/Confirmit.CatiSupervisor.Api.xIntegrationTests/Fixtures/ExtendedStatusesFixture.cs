using System;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class ExtendedStatusesImp : FixtureImp
    {
        public IExtendedStatuses ExtendedStatusesService { get; set; }

        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope())
            {
                ExtendedStatusesService = scope.GetService<IExtendedStatuses>();
            }
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<IExtendedStatuses>(BaseUri, false);
        }
        
        public async Task<IUserContext> CreateUserContextWithSystemCatiSuperviseSurveys()
        {
            return await CreateUserAsync([SystemPermissions.SystemCatiSuperviseSurveys], null, false);
        }
    }
}