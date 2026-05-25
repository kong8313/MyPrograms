using System.Threading.Tasks;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class ChatsFixture : FixtureImp
    {
        public IInterviewers InterviewersService { get; set; }
        public IChats ChatsService { get; set; }

        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope())
            {
                InterviewersService = scope.GetService<IInterviewers>();
                ChatsService = scope.GetService<IChats>();
            }
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<IChats>(BaseUri, false);
            services.AddConfirmitClient<IInterviewers>(BaseUri, false);
        }
    }
}
