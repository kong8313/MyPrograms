using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Mocks;
using Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;
using Confirmit.Configuration;
using Confirmit.NetCore.Cati.Framework;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures.Authorization;
using Confirmit.NetCore.SurveyDesign.Sdk;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MultimodeSupervisorService;
using IConfiguration = Microsoft.Extensions.Configuration.IConfiguration;
using TestDataExtensions = Confirmit.NetCore.Cati.TestFramework.SystemBuilder.TestDataExtensions;
using Company = Confirmit.NetCore.Cati.TestFramework.Data.Company;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures.Common
{
    public class FixtureImp : FixtureBase
    {
        private const string DefaultCompanyName = "TestCompany";
        private const string DefaultCompanyNameWithDialer = "TestCompany(TelephonyTests2)";
        private const string DefaultCompanyNameWithSystemSettings = "TestCompany(CatiSupervisor_SystemSettings)";
        
        protected Uri BaseUri;
        
        public int TestCompanyId { get; private set; }
        protected virtual CatiTestCompany TestCompany => CatiTestCompany.Default;

        public string TestCompanyName
        {
            get
            {
                string name = TestCompany switch
                {
                    CatiTestCompany.WithDialer => DefaultCompanyNameWithDialer,
                    CatiTestCompany.WithSystemSettings => DefaultCompanyNameWithSystemSettings,
                    _ => DefaultCompanyName
                };

                return AdjustCompanyName(name);
            }
        }

        protected ISqlConnectionProvider _sqlConnectionProvider { get; set; }
        private RetryCaller _retryCaller { get; set; }

        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            _sqlConnectionProvider = new SqlConnectionProvider();
            _retryCaller = new RetryCaller();

            TestCompanyId = await BackendInitializer.OnTestStart(this);
        }

        protected override void AddLocalServices(IServiceCollection services)
        {
            BaseUri = GetServiceUri();
            services.AddConfirmitClient<ISwagger>(BaseUri);
            services.AddConfirmitClient<IHealthz>(BaseUri);
            services.AddConfirmitClient<IAdmin>(BaseUri, false, null, true);

            services.AddScoped<CatiWebServices>();
            services.AddSingleton<IServiceFixture>(this);
            services.AddScoped<IHostApplicationLifetime, HostApplicationLifetimeStub>();
            services.AddMemoryCache();
            TestDataExtensions.Initialize(services);
            
            CatiFrameworkBootstrapper.RegisterServices(services);

            services.AddScoped<INamingConvention>(_ => new CatiNamingConvention(TestCompanyName));
        }

        private string AdjustCompanyName(string companyName)
        {
            var configuration = ServiceProvider.GetService<IConfiguration>();
            return Converter.AdjustCompanyName(configuration, companyName);
        }

        public override string Scope => "catisupervisor surveydesign";

        public async Task<IUserContext> CreateUserAsync(string[] permissions, TestContext context = null, bool forceAddNormalRole = true)
        {
            var companyName = context?.Company?.Data?.Name ?? TestCompanyName;
            
            using var scope = CreateScope(Admin);
            var client = scope.GetTestClient();

            var normalUser = await client.CreateUserAsync(null, permissions, companyName, forceAddNormalRole: forceAddNormalRole);
            var normalUserContext = await GetUserContextAsync(normalUser);
            return normalUserContext;
        }
        
        public async Task<IUserContext> CreateAdminUserAsync(TestContext context = null)
        {
            var companyName = context?.Company?.Data?.Name ?? TestCompanyName;
            
            using (var scope = CreateScope(Admin))
            {
                var client = scope.GetTestClient();

                var testAdmin = await client.CreateAdminUserAsync(companyName);
                var adminContext = await GetUserContextAsync(testAdmin);
                return adminContext;
            }
        }

        public async Task<int> CreateNewInterviewer(IInterviewers interviewersService, CreateInterviewerModel interviewer)
        {
            var response = await _retryCaller.CallAsync(async () => await interviewersService.CreateInterviewer(interviewer), "Can't create a new person.");
            var responseContent = await response.Content.ReadAsStringAsync();
            return Convert.ToInt32(responseContent);
        }

        private readonly Random _random = new();

        public CreateInterviewerModel GenerateNewTestPerson()
        {
            return new CreateInterviewerModel {
                AgentType = AgentType.LiveAgent,
                AssignmentListMode = PersonAssignmentListMode.AssignedCallsOnly,
                CallCenterId = 1,
                Description = "test",
                DialType = DialType.Cellphone,
                CallGroupId = 0,
                Location = "test",
                Name = "Test" + _random.Next(),
                ParentGroups = [],
                Password = "test",
                TaskChoiceMode = AgentTaskChoiceMode.Automatic,
                Permissions = TaskChoicePermissions.Automatic
            };
        }

        public async Task AssignPermissions(string surveyId, IUserContext user, AccessLevel accessLevel, TestContext context, params SurveyObjectPermission[] objectPermissions)
        {
            using (var surveyOwnerScope = CreateScope(await CreateAdminUserAsync(context)))
            {
                var client = surveyOwnerScope.GetService<IConfirmitSurveyPermissionsClient>();
                var payload = new SurveyPermissions { AccessLevel = accessLevel, ObjectPermissions = objectPermissions };
                await client.AssignPermissions(surveyId, user.UserId, payload, CancellationToken.None);
            }
        }

        public override Task<IUserContext> CreateEndUserContextAsync(string scope, FixtureTokenIssueType tokenIssueType = FixtureTokenIssueType.ResourceOwnerClient)
        {
            // Skip end user creation since we don't use end users
            return Task.FromResult<IUserContext>(null);
        }

        public Company GetCompanyWithDialer() => new() { Name = DefaultCompanyNameWithDialer, Alias = DefaultCompanyNameWithDialer };

        private Uri GetServiceUri()
        {
            var developmentHostname = Environment.GetEnvironmentVariable("Confirmit__Development__Host");
            var environmentVariable = Environment.GetEnvironmentVariable("Confirmit__Deployment__Hostname");

            if (!string.IsNullOrWhiteSpace(developmentHostname))
                return new Uri(developmentHostname);

            if (!string.IsNullOrWhiteSpace(environmentVariable))
                return new Uri($"http://{environmentVariable}");

            var url = new Uri(ConfirmitConfiguration.GetStringValue("MultimodeWebServiceURL", null));
            return BaseUri = new UriBuilder(url.Scheme, url.Host, url.Port, "api/catisupervisor").Uri;
        }

    }
}