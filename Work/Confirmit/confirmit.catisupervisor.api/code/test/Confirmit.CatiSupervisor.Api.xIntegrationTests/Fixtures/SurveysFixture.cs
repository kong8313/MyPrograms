using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using Dapper;
using System;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.Accounts.Sdk;
using Confirmit.NetCore.Accounts.Sdk.Models;
using Confirmit.NetCore.Cati.Management.Sdk;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services;
using Confirmit.NetCore.Identity.Sdk.Claims;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.SurveyDesign.Sdk;
using Confirmit.NetCore.TaskSystem.Sdk;
using Confirmit.SurveyDesign.Model.SurveySettings;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class SurveysFixture : FixtureImp
    {
        public ISurveys SurveysService { get; set; }
        public IConfirmitSurveyClient SurveyClient { get; set; }
        public IInterviews InterviewsService { get; set; }
        public IConfiguration ConfigurationService { get; set; }
        public ISurveyAssignments SurveyAssignmentsClient { get; set; }
        public IConfirmitAccountsClient AccountsClient { get; set; }
        public CatiManagementClient CatiClient { get; set; }
        public RespondentService RespondentService { get; set; }
        
        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            using (var scope = CreateScope())
            {
                SurveysService = scope.GetService<ISurveys>();
                InterviewsService = scope.GetService<IInterviews>();
                SurveyClient = scope.GetService<IConfirmitSurveyClient>();
                ConfigurationService = scope.GetService<IConfiguration>();
                SurveyAssignmentsClient = scope.GetService<ISurveyAssignments>();
                AccountsClient = scope.GetService<IConfirmitAccountsClient>();
                CatiClient = scope.GetService<CatiManagementClient>();
                RespondentService = scope.GetService<RespondentService>();
            }
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            base.AddLocalServices(services);

            services.AddConfirmitClient<ISurveys>(BaseUri, false);
            services.AddConfirmitClient<IInterviews>(BaseUri, false);
            services.AddConfirmitClient<IInterviewers>(BaseUri, false);
            services.AddConfirmitClient<IConfiguration>(BaseUri, false);
            services.AddConfirmitClient<ISurveyAssignments>(BaseUri, false);
            services.AddConfirmitAccountsClient();
            services.AddConfirmitSurveyClient();
            services.AddScoped<RespondentService>();
            services.AddScoped<CatiManagementClient>();
        }

        public async Task RunBvSampleStatusSummaryDelta(int companyId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            await connection.ExecuteAsync("BvSpSampleStatusSummaryProcessDelta", commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task RunBvSpAggregateSurveyProcessDelta(int companyId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            await connection.ExecuteAsync("BvSpAggregateSurveyProcessDelta", commandType: System.Data.CommandType.StoredProcedure);
        }
        public async Task RunBvSpSvyScheduleRuntimeStatistics_ProcessDelta(int companyId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            await connection.ExecuteAsync("BvSpSvyScheduleRuntimeStatistics_ProcessDelta", commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task RunBvSpAlert_RecalculateAll(int companyId)
        {
            using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            await connection.ExecuteAsync("BvSpAlert_RecalculateAll", new { Now = DateTime.UtcNow }, commandType: System.Data.CommandType.StoredProcedure);
        }

        public async Task<IUserContext> CreateUserContextWithSystemCatiSuperviseSurveys(TestContext context)
        {
            return await CreateUserAsync([SystemPermissions.SystemCatiSuperviseSurveys], context, false);
        }
        
        public async Task<IUserContext> CreateUserWithPermissions(IUserContext context, string companyName, string[] permissions)
        {
            using var scope = CreateScope(context);
            var testClient = scope.GetTestClient();
            var user = await testClient.CreateUserAsync(companyName: companyName, permissions: permissions);
            return await GetUserContextAsync(user);
        }
        
        public async Task<IUserContext> CreateUserContextWithSystemCatiAdministrate(TestContext context)
        {
            return await CreateUserAsync([SystemPermissions.SystemCatiAdministrate], context, false);
        }

        public async Task<IEnumerable<dynamic>> GetInterviewerLoggedInTask(int companyId, int interviewerId)
        {
            var query = @"SELECT * FROM [dbo].[BvTasks] WHERE PersonSID=@InterviewerId";
            using var connection = new SqlConnectionProvider().GetConnectionForSpecificCompany(companyId);

            return await connection.QueryAsync(query, new { InterviewerId = interviewerId });
        }

        public async Task<int> GetSurveyId(int companyId, string projectId)
        {
            var query = @"select SID from BvSurvey where [Name] = @ProjectId";
            await using var connection = new SqlConnectionProvider().GetConnectionForSpecificCompany(companyId);

            return await connection.QuerySingleAsync<int>(query, new { ProjectId = projectId });
        }
        
        public async Task<SharedCompanyInfo> CreateSharedCatyCompanyWithSurvey(int parentCompanyId)
        {
            const int sharedCatiAddon = 76;
            
            ProjectInfo projectInfo;
            var childCompanyName = Guid.NewGuid().ToString();
            var userContext = await GetAdminUserContextInTestCompanyAsync(childCompanyName);
            int companyId;
            using (var scope = CreateScope(userContext))
            {
                companyId = (await AccountsClient.GetCompanyByNameAsync(childCompanyName)).Id;
                
                using (var cn = new SqlConnection(DbLib.GetConfirmlogConnectInfo().GetConnectStringWithDatabase()))
                {
                    cn.Open();

                    var cmdText = "UPDATE [company] SET " +
                                  "[ParentCatiCompanyId] = @ParentCatiCompanyId, " +
                                  "[CatiCompanyIdentifier] = @companyName " +
                                  "WHERE [companyId] = @CompanyId";

                    var cmd = new SqlCommand(cmdText, cn);
                    cmd.Parameters.AddWithValue("@ParentCatiCompanyId", parentCompanyId);
                    cmd.Parameters.AddWithValue("@companyName", childCompanyName);
                    cmd.Parameters.AddWithValue("@CompanyId", companyId);

                    cmd.ExecuteNonQuery();
                }
            
                await AccountsClient.AddCompanyAddOnAsync(companyId, (CompanyAddOns)sharedCatiAddon);
                
                var testClient = scope.GetService<IConfirmitIntegrationTestsClient>();
                var taskSystemClient = scope.GetService<IConfirmitTaskSystemClient>();
                
                projectInfo = await testClient.CreateSurveyAsync("SharedSurvey_" + Guid.NewGuid());
                projectInfo.IsCatiSurvey = true;
                await SurveyClient.PutSurveyInfo(projectInfo.ProjectId, projectInfo, CancellationToken.None);
                
                await LaunchProjectWithRetryAsync(testClient, taskSystemClient, projectInfo, userContext.Principal);
            }
            
            return new SharedCompanyInfo 
            { 
                CompanyId = companyId, 
                CompanyName = childCompanyName, 
                ProjectId = projectInfo.ProjectId, 
                SurveyId = await GetSurveyId(companyId, projectInfo.ProjectId) 
            };
        }
        
        public async Task<int> GenerateBatchId()
        {
            await using var connection = SqlConnectionBuilder.GetSqlConnection(DbLib.GetConfirmConnectInfo());
            var query = "SELECT NEXT VALUE FOR BatchIdSeq";
            return await connection.QuerySingleAsync<int>(query);
        }
        
        private async Task LaunchProjectWithRetryAsync(
            IConfirmitIntegrationTestsClient testClient, IConfirmitTaskSystemClient taskSystemClient, ProjectInfo projectInfo, ClaimsPrincipal user)
        {
            const int attempts = 3;
            for (var i = 0; i < attempts; i++)
            {
                try
                {
                    var ti = await taskSystemClient.RunAdHocTaskAsync(new AdHocTask
                    {
                        UserName = user.UserName(),
                        CompanyId = user.CompanyId(),
                        ProjectId = projectInfo.ProjectId,
                        TaskType = 43,
                        CreatedByUserId = user.UserName(),
                        Parameters = new Dictionary<string, string>
                        {
                            {"AssemblyName", "Firmglobal.Confirmit.Tasks"},
                            {"TaskType", "Firmglobal.Confirmit.Tasks.SurveyEngine.LaunchSurvey"},
                            {"GenerateDbOption", "Rebuild"},
                            {"GenerateWiOption", "WiNet"},
                            {"deleteOld", "0"},
                            {"SuppressDesignLogLogging", "1"}
                        }
                    });

                    await testClient.WaitForTaskCompletion(ti.Id, 300, 2);
                    break;
                }
                catch
                {
                    if (i == attempts - 1)
                    {
                        throw;
                    }
                }
            }
        }
      
        private async Task<IUserContext> GetAdminUserContextInTestCompanyAsync(string companyName)
        {
            using (var scope = CreateScope(await GetAdminContextAsync()))
            {
                var client = scope.GetTestClient();

                var testAdmin = await client.CreateAdminUserAsync(companyName);
                var adminContext = await GetUserContextAsync(testAdmin);
                return adminContext;
            }
        }
    }
}
