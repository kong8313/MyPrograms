using System;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.Cati.Agent.Domain.Services;
using Confirmit.Cati.Agent.Infrastructure.Settings;
using Confirmit.Cati.Agent.xIntegrationTests.Refit.Models;
using Confirmit.Cati.Agent.xIntegrationTests.Clients;
using Confirmit.Cati.Agent.xIntegrationTests.Tools;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;
using Confirmit.NetCore.Accounts.Sdk;
using Confirmit.NetCore.Accounts.Sdk.Models;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;
using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services;
using Confirmit.NetCore.Client;
using TestDataExtensions = Confirmit.NetCore.Cati.TestFramework.SystemBuilder.TestDataExtensions;

namespace Confirmit.Cati.Agent.xIntegrationTests.Fixtures
{
    public class FixtureImp : FixtureBase
    {
        private string RandomName(string prefix) => $"{prefix}_{Guid.NewGuid()}";
        public const string DefaultCompanyName = "TestCompany";
        public int DefaultCompanyId { get; private set; }

        protected IUserContext AdminContext { get; set; }

        protected override void AddLocalServices(IServiceCollection services)
        {;
            services.AddConfirmitClient<ISupervisorAdminClient>("Confirmit.CatiSupervisor.Api");
            services.AddConfirmitClient<ISupervisorHubClient>("Confirmit.CatiSupervisor.Api");
            services.AddConfirmitClient<IHubClient>("Confirmit.Hub.Api");
            services.AddConfirmitClient<IFeatureToggleClient>("metadata");
            services.AddConfirmitClient<ITaskManagementClient>("taskSystem");
            services.AddSingleton<IProcessAndEnvironmentInfo, ProcessAndEnvironmentInfo>();

            services.AddScoped<ISqlConnectionProvider, SqlConnectionProvider>();
            services.AddScoped<ICompanyQueries, CompanyQueries>();
            services.AddScoped<IDatabaseAppLockQueries, DatabaseAppLockQueries>();

            services.AddScoped<ActivityLogService>();
            services.AddScoped<IUserInfo, StubUserInfo>();
            services.AddScoped<IWaitingService, StubWaitingService>();
            services.AddScoped<CallHistoryHubSettingsProvider>();
            services.AddScoped<IHubSynchronizationService, HubSynchronizationService>();
            
            services.AddScoped<CatiWebServices>();
            services.AddSingleton<IServiceFixture>(this);
            TestDataExtensions.Initialize(services);
        }

        public override string Scope => "catisupervisor catiinterviewer api.tasksystem.write api.tasksystem.read hub api.catiinterviewer.write surveydesign";


        public override async Task InitializeAsync()
        {
            await base.InitializeAsync();

            await CreateUserContextAsync(); // call this to create test company if needed
            AdminContext = await GetAdminContextAsync();

            using var scope = CreateAdminUserScope();
            var accountsClient = scope.GetService<IConfirmitAccountsClient>();
            DefaultCompanyId = (await accountsClient.GetCompanyByNameAsync(DefaultCompanyName)).Id;
        }

        public IServiceScope CreateAdminUserScope()
        {
            return CreateScope(AdminContext);
        }
        
        public async Task<IUserContext> CreateAdminUserAsync(TestContext context = null)
        {
            var companyName = context?.Company?.Data?.Name ?? DefaultCompanyName;
            
            using (var scope = CreateScope(Admin))
            {
                var client = scope.GetTestClient();

                var testAdmin = await client.CreateAdminUserAsync(companyName);
                var adminContext = await GetUserContextAsync(testAdmin);
                return adminContext;
                
            }
        }
        
        public async Task<Company> CreateCompany()
        {
            using var scope = CreateScope(AdminContext);
            var testClient = scope.GetTestClient();

            return await testClient.CreateCompanyAsync(RandomName("CA_Company"), new [] { CompanyAddOns.Capi });
        }

        public async Task DeleteCompany(int companyId)
        {
            using var scope = CreateScope(AdminContext);
            var client = scope.GetService<IConfirmitAccountsClient>();

            await client.DeleteCompanyAsync(companyId);
        }
        
        public async Task<IUserContext> GetTrustedSubsystemContext()
        {
            const string supervisorApiScopes = "catisupervisor api.catisupervisor.read";
            return await GetTrustedSubsystemContextAsync(supervisorApiScopes);
        }
    }
}