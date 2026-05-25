using System.Threading.Tasks;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Dapper;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class MonitoringFixture : FixtureImp
    {
        public IMonitoring MonitoringService { get; set; }

        private IInterviewers InterviewersService { get; set; }

        public async Task<int> CreateNewInterviewer()
        {
            using (CreateScope(User))
            {
                var testInterviewer = GenerateNewTestPerson();
                return await CreateNewInterviewer(InterviewersService, testInterviewer);
            }
        }

        public async Task<IUserContext> GetSupervisorApiReadContext()
        {
            const string supervisorApiScopes = "catisupervisor api.catisupervisor.read";
            return await GetTrustedSubsystemContextAsync(supervisorApiScopes);
        }

        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope())
            {
                InterviewersService = scope.GetService<IInterviewers>();
                MonitoringService = scope.GetService<IMonitoring>();
            }
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<IMonitoring>(BaseUri, false);
            services.AddConfirmitClient<IInterviewers>(BaseUri, false);
        }
        
        public async Task<string> GetLiveMonitoringState(int companyId, int surveyId, int interviewerId)
        {
            const string query = "SELECT JsonContext FROM BvTasks WHERE SurveySID = @SurveySid AND PersonSID = @PersonSid";

            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return await connection.QueryFirstOrDefaultAsync<string>(query,
                new
                {
                    SurveySid = surveyId,
                    PersonSid = interviewerId,
                });
        }
    }
}
