using System;
using System.Threading.Tasks;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class RespondentsSynchronizationFixture : FixtureImp
    {
        public IRespondents RespondentsService { get; set; }
        public ISurveys SurveysService { get; set; }
        public IAsyncOperations AsyncOperationsService { get; set; }


        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope())
            {
                RespondentsService = scope.GetService<IRespondents>();
                SurveysService = scope.GetService<ISurveys>();
                AsyncOperationsService = scope.GetService<IAsyncOperations>();
            }
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<IRespondents>(BaseUri, false);

            services.AddConfirmitClient<ISurveys>(BaseUri, false);

            services.AddConfirmitClient<IAsyncOperations>(BaseUri, false);
        }
    }
}
