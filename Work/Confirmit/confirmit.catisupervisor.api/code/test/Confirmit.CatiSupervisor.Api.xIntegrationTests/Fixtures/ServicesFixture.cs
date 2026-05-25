using System;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.NetCore.Cati.Framework.Common;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class ServicesFixture : FixtureImp
    {
        public IService ServiceClient { get; set; }
        public ITrustedInterviews TrustedInterviewsClient { get; set; }
        public ITrustedInterviewers TrustedInterviewersClient { get; set; }
        public ILinkedInterviews LinkedInterviewsClient { get; set; }
        public IActiveInterviewerSessions ActiveInterviewerSessionsClient { get; set; }

        private IInterviewers InterviewersService { get; set; }
        
        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope())
            {
                InterviewersService = scope.GetService<IInterviewers>();
                ServiceClient = scope.GetService<IService>();
                TrustedInterviewsClient = scope.GetService<ITrustedInterviews>();
                TrustedInterviewersClient = scope.GetService<ITrustedInterviewers>();
                ActiveInterviewerSessionsClient = scope.GetService<IActiveInterviewerSessions>();

                LinkedInterviewsClient = scope.GetService<ILinkedInterviews>();
            }
        }

        public async Task<IUserContext> GetSupervisorApiReadContext()
        { 
            const string supervisorApiScopes = "catisupervisor api.catisupervisor.read";
            return await GetTrustedSubsystemContextAsync(supervisorApiScopes);
        }
        
        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<IService>(BaseUri, false);
            services.AddConfirmitClient<ITrustedInterviews>(BaseUri, false);
            services.AddConfirmitClient<ITrustedInterviewers>(BaseUri, false);
            services.AddConfirmitClient<IActiveInterviewerSessions>(BaseUri, false);
            services.AddConfirmitClient<ILinkedInterviews>(BaseUri, false);
           
            services.AddConfirmitClient<IInterviewers>(BaseUri, false);
        }
        
        public async Task<int> CreatePersonDeferredMonitoring(int companyId, int interviewerId, int surveySID, int interviewId)
        {
            var query = @"
                INSERT INTO BvPersonDeferredMonitoring
                (
                    [PersonSID],
                    [Surveysid],
                    [InterviewID],
                    [TimeStamp],
                    [EventsFile],
                    [CallCenterId],
                    [IsComplete]
                )
                VALUES
                (
                    @PersonSID,
                    @Surveysid,
                    @InterviewId,
                    '2022-05-30 12:22:15.973',
                    @Bytes,
                    1,
                    0
                );
                SELECT SCOPE_IDENTITY();";

            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            var id = await connection.ExecuteScalarAsync<int>(query, new
            {
                PersonSID = interviewerId,
                Surveysid = surveySID,
                InterviewId = interviewId,
                Bytes = Array.Empty<byte>()
            });

            return id;
        }

        public async Task<BvSvySchedule> GetCall(int companyId, int surveyId, int interviewId)
        {
            var sql = "SELECT * FROM BvSvySchedule WHERE SurveySID = @surveyId AND InterviewID = @interviewId";
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return await connection.QueryFirstOrDefaultAsync<BvSvySchedule>(sql, new { surveyId, interviewId });
        }

        public async Task<BvTasks> GetTask(int companyId, int surveyId, int interviewerId)
        {
            var sql = "SELECT * FROM BVTasks WHERE SurveySID = @surveyId AND PersonSID = @interviewerId";
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return await connection.QueryFirstOrDefaultAsync<BvTasks>(sql, new { surveyId, interviewerId });
        }

        public async Task UpdateLinkedChainInBvTask(int companyId, int surveyId, int interviewerId, string linkedChain)
        {
            var sql = "UPDATE BVTasks SET LinkedChain=@linkedChain WHERE SurveySID = @surveyId AND PersonSID = @interviewerId";
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.ExecuteAsync(sql, new { @linkedChain, surveyId, interviewerId });
        }

        public async Task<BvHistory> GetHistoryRecord(int companyId, int surveyId, int interviewerId, int interviewId)
        {
            var sql = "SELECT * FROM BvHistory WHERE SurveyId = @surveyId AND InterviewId = @interviewId AND PersonSID = @interviewerId";
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return await connection.QueryFirstOrDefaultAsync<BvHistory>(sql, new { surveyId, interviewId, interviewerId });
        }

        public async Task<CallState> GetCallState(int companyId, int surveyId, int interviewId)
        {
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            var sql = "SELECT [CallState] FROM [BvSvySchedule] WHERE [SurveySID] = @surveyId AND [InterviewID] = @interviewId";
            int state = await connection.QueryFirstAsync<int>(sql, new { surveyId, interviewId });
            return (CallState)state;
        }
    }
}