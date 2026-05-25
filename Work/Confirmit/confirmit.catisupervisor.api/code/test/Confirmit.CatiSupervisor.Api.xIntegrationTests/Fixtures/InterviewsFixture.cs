using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.NetCore.SurveyDesign.Sdk;
using Dapper;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Data;
using System.Diagnostics;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class InterviewsFixture : FixtureImp
    {
        public IInterviews InterviewsService { get; set; }
        public ICallCenters CallCentersClient { get; set; }
        public ISearchableFields SearchableFieldsService { get; set; }
        public ICallManagementOperationsClient CallManagementOperationsClient { get; set; }
        public IAsyncOperations AsyncOperationsClient { get; set; }

        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope())
            {
                InterviewsService = scope.GetService<IInterviews>();
                CallCentersClient = scope.GetService<ICallCenters>();
                SearchableFieldsService = scope.GetService<ISearchableFields>();
                CallManagementOperationsClient = scope.GetService<ICallManagementOperationsClient>();
                AsyncOperationsClient = scope.GetService<IAsyncOperations>();
            }
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitSurveyClient();
            services.AddConfirmitClient<IInterviews>(BaseUri, false);
            services.AddConfirmitClient<ICallCenters>(BaseUri, false);
            services.AddConfirmitClient<ICallManagementOperationsClient>(BaseUri, false);
            services.AddConfirmitClient<IAsyncOperations>(BaseUri, false);
            services.AddConfirmitClient<ISearchableFields>(BaseUri, false);
        }

        public async Task<IUserContext> CreateUserContextWithSystemCatiSupervisePermission(TestContext context)
        {
            return await CreateUserAsync([SystemPermissions.SystemCatiSuperviseSurveys], context, true);
        }

        public async Task AssignCallToInterviewer(int companyId, int personId, int surveyId, int interviewId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var sql = "UPDATE BvSvySchedule SET ExplicitSID = @personId WHERE SurveySID = @surveyId AND InterviewID = @interviewId";

            await connection.ExecuteAsync(sql, new { personId, surveyId, interviewId });
        }

        public async Task<int> GetCallId(int companyId, int surveyId, int interviewId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var sql = "SELECT ID FROM  BvSvySchedule  WHERE SurveySID = @surveyId AND InterviewID = @interviewId";

            return await connection.ExecuteScalarAsync<int>(sql, new { surveyId, interviewId });
        }

        public async Task DeleteCall(int companyId, int surveyId, int interviewId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var sql = "DELETE FROM  BvSvySchedule  WHERE SurveySID = @surveyId AND InterviewID = @interviewId";

            await connection.ExecuteAsync(sql, new { surveyId, interviewId });
        }

        public async Task CreateAppointment(int companyId, int surveyId, int interviewId, DateTime apptTime, DateTime expirationTime)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var sql =
                @"INSERT INTO 
                BvAppointment 
                (SurveySID, InterviewSID, Time, ExpTime, State, ContactName)
                VALUES
                (
                    @surveyId,
                    @interviewId,
                    @apptTime,
                    @expirationTime,
                    1,
                    ''
                );
                SELECT SCOPE_IDENTITY();";

            var apptId = await connection.ExecuteScalarAsync<int>(sql, new { surveyId, interviewId, apptTime, expirationTime });


            sql = "UPDATE BvSvySchedule SET ApptID = @apptId WHERE SurveySID = @surveyId AND InterviewID = @interviewId";

            await connection.ExecuteAsync(sql, new { apptId, surveyId, interviewId });
        }

        public async Task SetLastCall(int companyId, int personId, DateTime time, int surveyId, int interviewId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var sql = "UPDATE BvInterview SET LastCallPersonSID = @personId, LastCallTime = @time WHERE SurveySID = @surveyId AND ID = @interviewId";

            await connection.ExecuteAsync(sql, new { personId, surveyId, time, interviewId });
        }

        public async Task UpdateHidePiiAsync(int companyId, int callCenterId, bool hidePii)
        {
            var query = @"UPDATE [BvCallCenter]
                  SET HidePii = @HidePii
                  WHERE ID = @CallCenterId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new { HidePii = hidePii, CallCenterId = callCenterId });
            }
        }

        public async Task SetInterviewExpireTime(int companyId, int surveyId, int interviewId, DateTime expirationTime)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var sql = "UPDATE BvSvySchedule SET ExpireTime = @expirationTime WHERE SurveySID = @surveyId AND InterviewID = @interviewId";

            await connection.ExecuteAsync(sql, new { surveyId, interviewId, expirationTime });
        }

        public async Task DisableCall(int companyId, int surveyId, int interviewId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var sql = "DELETE FROM BvSvySchedule WHERE SurveySID = @surveyId AND InterviewID = @interviewId;";

            await connection.ExecuteAsync(sql, new { surveyId, interviewId });
        }

        public async Task<BvAsyncOperationQueue> WaitOperationCompleted(int operationId)
        {
            var stopWatch = new Stopwatch();
            stopWatch.Start();
            while (true)
            {
                var operation = await AsyncOperationsClient.GetAsyncOperation(operationId);
                switch ((AsyncOperationState)operation.State)
                {
                    case AsyncOperationState.Completed:
                        return operation;
                    case AsyncOperationState.Queued:
                    case AsyncOperationState.Executing:
                        break;
                    default:
                        throw new Exception($"Operation {operation.Title} ID= {operationId} failed to complete");
                }

                if (stopWatch.Elapsed.TotalMinutes > 1)
                    throw new Exception($"Operation {operation.Title} ID= {operationId} failed to complete within 1 minute");

                await Task.Delay(1000);
            }
        }
    }
}
