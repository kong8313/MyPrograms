using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Cati.Framework.Services.DataAccess;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class CallCentersImp : FixtureImp
    {
        public ICallCenters CallCentersClient { get; set; }
        private ICallCenterRepository CallCenterRepository { get; set; }
        
        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope(User))
            {
                CallCentersClient = scope.GetService<ICallCenters>();
                CallCenterRepository = scope.GetService<ICallCenterRepository>();
            }
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<ICallCenters>(BaseUri, false);
        }
        
        public async Task<IUserContext> CreateUserContextWithSystemCatiAdministratePermission()
        {
            return await CreateUserAsync([SystemPermissions.SystemCatiAdministrate], null, false);
        }

        public async Task<int> GetDefaultCallCenterTimezoneId()
        {
            var callCenter = await CallCenterRepository.GetDefaultCallCenter(TestCompanyId);
            return callCenter.LocalTimezoneId;
        }
    }
}