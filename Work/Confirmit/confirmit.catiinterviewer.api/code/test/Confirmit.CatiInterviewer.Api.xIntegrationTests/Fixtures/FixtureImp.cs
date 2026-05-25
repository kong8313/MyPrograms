using System;
using System.Net;
using System.Net.Http;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Clients;
using Microsoft.Extensions.DependencyInjection;
using Refit;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.Controllers.Dto;
using Confirmit.CatiInterviewer.Api.Providers;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools;
using Newtonsoft.Json;
using Xunit;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services;
using System.Linq;
using System.Threading;
using Confirmit.CatiInterviewer.Api.DAL;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.Services.ActivityLogging;
using Confirmit.CatiInterviewer.Api.Services.Factories;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using Confirmit.CatiInterviewer.Api.xIntegrationTests.Mocks;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.NetCore.IntegrationTestFramework.Identity;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Http;
using Polly;
using Polly.Extensions.Http;
using TestContext = Confirmit.NetCore.Cati.TestFramework.TestContext;
using TestDataExtensions = Confirmit.NetCore.Cati.TestFramework.SystemBuilder.TestDataExtensions;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures
{
    public class FixtureImp : FixtureBase
    {
        protected override void AddLocalServices(IServiceCollection services)
        {
            var uri = GetServiceUri();
            services.AddConfirmitClient<ISwagger>(uri);
            services.AddConfirmitClient<IHealthz>(uri);

            services.AddScoped(p =>
            {

                var consoleClient = HttpClientFactory.Create(new ConsoleHttpClientHandler(p), GetRetryHttpMessageHandler());
                consoleClient.BaseAddress = new Uri($"{uri.AbsoluteUri}");
                return RestService.For<IInterviewerApi>(consoleClient, new RefitSettings
                {
                    ContentSerializer = new NewtonsoftJsonContentSerializer(
                    new JsonSerializerSettings
                    {
                        TypeNameHandling = TypeNameHandling.Auto
                    })
                });
            });
            services.AddScoped(p =>
            {
                var consoleClient = HttpClientFactory.Create(new ConsoleHttpClientHandler(p), GetRetryHttpMessageHandler());
                consoleClient.BaseAddress = new Uri($"{uri.AbsoluteUri}");
                return RestService.For<IPerformanceMetricsApi>(consoleClient);
            });
            services.AddConfirmitClient<INotifications>(uri);
            services.AddConfirmitClient<ISupervisorClient>("Confirmit.CatiSupervisor.Api");
            services.AddScoped<ConsoleTokenProvider>();
            services.AddSingleton<IServiceFixture>(this);
            services.AddScoped<CatiWebServices>();
            services.AddSingleton<IMultimodeServiceFactory, MultimodeServiceFactory>();
            services.AddSingleton<WebServiceRetryCaller>();
            services.AddSingleton<IMessagesQueries, MessagesQueries>();
            services.AddSingleton<ILoginGroupQueries, LoginGroupQueries>();
            services.AddSingleton<IPersonService, PersonService>();
            services.AddScoped<ConsoleScopeService>();
            services.AddScoped<IHostApplicationLifetime, HostApplicationLifetimeStub>();
            TestDataExtensions.Initialize(services);
            
            services.AddSingleton<IActivityLogService, ActivityLogService>();
            services.AddSingleton<IActivityLogger, ActivityLogger>();
            services.AddSingleton<ActivityLoggerHelper>();
            services.AddSingleton<IActivityLogQueries, ActivityLogQueries>();
            services.AddScoped<IPersonQueries, PersonQueries>();
            services.AddScoped<IMessageBrokerService, MemoryMessageBrokerService>();
            
            AddDbServices(services);
        }

        private static void AddDbServices(IServiceCollection services)
        {
            // Providers
            services.AddSingleton<ISqlConnectionProvider, SqlConnectionProvider>();

            // DAL
            services.AddScoped<DataBaseQueries>();
        }

        public override string Scope => "catisupervisor surveydesign catiinterviewer api.catiinterviewer.write";

        private Uri GetServiceUri()
        {
            var developmentHostname = Environment.GetEnvironmentVariable("Confirmit__Development__Host");
            var environmentVariable = Environment.GetEnvironmentVariable("Confirmit__Deployment__Hostname");

            if (!string.IsNullOrWhiteSpace(developmentHostname))
                return new Uri(developmentHostname);

            if (!string.IsNullOrWhiteSpace(environmentVariable))
                return new Uri($"http://{environmentVariable}");

            return new Uri($"http://localhost/api/catiinterviewer");
        }

        private PolicyHttpMessageHandler GetRetryHttpMessageHandler()
        {
            var retryPolicy = HttpPolicyExtensions
                .HandleTransientHttpError()
                .WaitAndRetryAsync(3, _ => TimeSpan.FromSeconds(2));

            return new PolicyHttpMessageHandler(retryPolicy);
        }

        internal async Task<IServiceScope> CreateConsoleScopeAsync(TestContext context, string companyAlias, string login, string password, string stationId)
        {
            var scope = await CreateConsoleScopeAsync(context);

            var api = scope.GetService<IInterviewerApi>();
            var authData = new AuthData()
            { CompanyAlias = companyAlias, Login = login, Password = password, StationId = stationId };

            var authResponse = await api.AuthAsync(authData);

            Assert.Equal(HttpStatusCode.OK, authResponse.StatusCode);

            var jsonToken = await authResponse.Content.ReadAsStringAsync();
            var stringToken = JsonConvert.DeserializeObject<string>(jsonToken);
            scope.GetService<ConsoleTokenProvider>().Token = stringToken;

            var personId = context.Persons.Values.First(x => x.Data.Name == login).Id;
            scope.GetService<ConsoleScopeService>().AddLoggedInPerson(context.Company.Id, personId);
            return scope;
        }

        internal Task<IServiceScope> CreateConsoleScopeAsync(TestContext context, string personTag, string stationId = null)
        {
            var person = context.Persons[personTag];

            return CreateConsoleScopeAsync(context, context.Company.Data.Name, person.Data.Name, person.Data.Password, stationId);
        }

        internal async Task<IServiceScope> CreateConsoleScopeAsync(TestContext context = null)
        {
            var scope = CreateScope(await GetTrustedSubsystemContextAsync());
            scope.GetService<TestContextProvider>().Context = context;
            return scope;
        }
        
        internal async Task<IUserContext> CreateSupervisorScopeAsync(TestContext context = null)
        {
            var companyName = context?.Company?.Data?.Name;
            
            using (var scope = CreateScope(Admin))
            {
                var client = scope.GetTestClient();

                var testAdmin = await client.CreateAdminUserAsync(companyName);
                var adminContext = await GetUserContextAsync(testAdmin);
                return adminContext;
            }
        }

        public override async Task<IUserContext> GetTrustedSubsystemContextAsync()
        {
            IUserContext result = null;
            await Policy
                .Handle<HttpIOException>()
                .Or<TokenIssueException>()
                .WaitAndRetryAsync(3, _ => TimeSpan.FromMilliseconds(100)).ExecuteAsync(async () =>
                {
                    result = await base.GetTrustedSubsystemContextAsync();
                });

            return result;
        }
    }
}