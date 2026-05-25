using System;
using System.Threading.Tasks;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class InterviewerProductivityReportTemplateFixture : FixtureImp
    {
        public IInterviewerProductivityReportTemplate InterviewerProductivityReportTemplateService { get; set; }

        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();
            
            using (var scope = CreateScope())
            {
                InterviewerProductivityReportTemplateService = scope.GetService<IInterviewerProductivityReportTemplate>();
            }
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<IInterviewerProductivityReportTemplate>(BaseUri, false);
        }
    }
}