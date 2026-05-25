using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class AudioMonitoringFixture : DialersFixture
    {
        protected override CatiTestCompany TestCompany => CatiTestCompany.WithDialer;
        
        public IMonitoring MonitoringService { get; set; }
        public IAudioMonitoring AudioMonitoringService { get; set; }
        public IAdmin AdminService { get; private set; }
        private IInterviewers InterviewersService { get; set; }
        public IUserContext NormalMonitoringUserContext { get; set; }


        public IServiceScope CreateNormalUserScope()
        {
            return CreateScope(NormalMonitoringUserContext);
        }
        
        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            NormalMonitoringUserContext = await CreateUserAsync([SystemPermissions.SystemCatiSuperviseMonitor]);

            using (var scope = CreateScope())
            {
                InterviewersService = scope.GetService<IInterviewers>();
                AdminService = scope.GetService<IAdmin>();
                AudioMonitoringService = scope.GetService<IAudioMonitoring>();
                MonitoringService = scope.GetService<IMonitoring>();
            }
        }

        public async Task<int> CreateNewInterviewer()
        {
            using (CreateScope(User))
            {
                var testInterviewer = GenerateNewTestPerson();
                return await CreateNewInterviewer(InterviewersService, testInterviewer);
            }
        }

        public async Task<int> CreateNewInterviewer(IServiceScope scope)
        {
            using (scope)
            {
                var testInterviewer = GenerateNewTestPerson();
                return await CreateNewInterviewer(InterviewersService, testInterviewer);
            }
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<IAudioMonitoring>(BaseUri, false, null, true);
            services.AddConfirmitClient<IInterviewers>(BaseUri, false);
            services.AddConfirmitClient<IMonitoring>(BaseUri, false);
        }
    }
}
