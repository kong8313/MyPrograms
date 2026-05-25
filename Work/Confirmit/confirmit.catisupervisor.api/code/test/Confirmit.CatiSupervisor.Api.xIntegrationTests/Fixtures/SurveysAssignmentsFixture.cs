using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class SurveysAssignmentsFixture : FixtureImp
    {
        public ISurveyAssignments SurveyAssignmentsClient { get; set; }

        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope())
            {
                SurveyAssignmentsClient = scope.GetService<ISurveyAssignments>();
            }
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<ISurveyAssignments>(BaseUri, false);
        }
    }
}
