using Confirmit.NetCore.Client.ServiceResolving;
using Confirmit.NetCore.Common;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Configuration;
using Refit;
using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using IdentityModel.Client;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests.Fixtures
{
    /// <summary>
    /// Fixture for testing API endpoints against an in-memory web service when running in a dev enviroment
    /// When running outside of a development context, tests will run against the deployed service
    /// NOTE this fixture will soon be moved to Confirmit.NetCore.IntegrationTestFramework
    /// </summary>
    public class InMemoryServiceFixture : SlimFixtureBase, IDisposable
    {
        private IConfirmitServiceUriResolver _uriResolver;
        private bool? _useInMemoryTestServer;

        protected IServer InMemoryTestServer { get; private set; }
        protected HttpClient InMemoryHttpClient { get; private set; }

        public override string Scope => ScopeTests.IntrospectionScope;

        /// <summary>
        /// Refit settings for in-memory REST clients
        /// Override if your service requires non-standard settings
        /// </summary>
        protected virtual RefitSettings InMemoryClientSettings => new RefitSettings();

        protected override void AddLocalServices(IServiceCollection services)
        {
            // Here you can register any services that will be called directly in tests, including rest clients
            // No special registration magic is required for in-memory web service support, as long as you use GetRestClient<T>() instead of GetService<T>()
        }

        protected virtual void RegisterInMemoryTestServices(IServiceCollection services)
        {
            // If you need to override any application services with mocks/test versions, do so here
            // These registrations will be applied to the in-memory web service, and will override any default registrations
        }

        public override async ValueTask InitializeAsync()
        {
            await base.InitializeAsync();

            _uriResolver = await UriResolverFactory.CreateServiceUriResolver("Confirmit.CatiInterviewer.Api");
        }

        public void Dispose()
        {
            InMemoryTestServer?.Dispose();
        }

        /// <summary>
        /// Resets the in-memory test server
        /// </summary>
        public void ResetTestServer()
        {
            if (UseInMemoryTestServer)
            {
                InMemoryTestServer?.Dispose();
                InMemoryTestServer = CreateTestServer();
                InMemoryHttpClient = CreateTestClient();
            }
        }

        public new IServiceScope CreateScope(IUserContext userContext)
        {
            if (UseInMemoryTestServer && InMemoryHttpClient != null)
            {
                InMemoryHttpClient.SetBearerToken(userContext.Token);
            }

            return base.CreateScope(userContext);
        }

        /// <summary>
        /// Create a scope without token, this can be used for unauthenticated tests.
        /// </summary>
        /// <returns>Return scope</returns>
        public new IServiceScope CreateScope()
        {
            if (UseInMemoryTestServer && InMemoryHttpClient != null)
            {
                InMemoryHttpClient.SetBearerToken(string.Empty);
            }

            return base.CreateScope();
        }


        /// <summary>
        /// Instantiates a REST client for a given Refit interface, auto-injects the in-memory HTTP client if applicable
        /// </summary>
        /// <typeparam name="TInterface">The Refit interface</typeparam>
        /// <param name="serviceScope">The scope for the client</param>
        /// <returns></returns>
        public TInterface GetRestClient<TInterface>(IServiceScope serviceScope)
        {
            return UseInMemoryTestServer
                ? RestService.For<TInterface>(InMemoryHttpClient, InMemoryClientSettings)
                : serviceScope.ServiceProvider.GetService<TInterface>();
        }

        /// <summary>
        /// Checks environment variables to determine if the host should run in-memory or not
        /// Easiest way to ensure this happens is to set env variable Confirmit__UseInMemoryTestServer to true in .runsettings
        /// Override if you want to use different criteria for running in-memory
        /// </summary>
        protected virtual bool UseInMemoryTestServer
        {
            get
            {
                if (!_useInMemoryTestServer.HasValue)
                {
                    if (Environment.GetEnvironmentVariable("Confirmit__UseInMemoryTestServer") == "true")
                        _useInMemoryTestServer = true;
                    else
                        _useInMemoryTestServer = string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("Confirmit__Deployment__Hostname"));
                }
                    
                return _useInMemoryTestServer.Value;
            }
            set => _useInMemoryTestServer = value;
        }

        private IServer CreateTestServer()
        {
            var builder = new WebHostBuilder()
                .UseContentRoot(Directory.GetCurrentDirectory())
                .UseEnvironment("Development")
                .ConfigureAppConfiguration((hostingContext, config) =>
                {
                    config.AddJsonFile("appsettings.json");
                    config.AddJsonFile("appsettings.Development.json", optional: true);
                    config.AddEnvironmentVariables();
                })
                .ConfigureLogging((loggingBuilder) =>
                {
                    loggingBuilder.AddConfiguration();
                    loggingBuilder.AddConsole();
                    loggingBuilder.AddDebug();
                    loggingBuilder.SetMinimumLevel(LogLevel.Trace);
                })
                .ConfigureServices(services => services.AddSingleton(_uriResolver))
                .UseStartup<Startup>()
                .ConfigureTestServices(services =>
                {
                    RegisterInMemoryTestServices(services);
                });

            return new TestServer(builder);
        }

        private HttpClient CreateTestClient() => ((TestServer)InMemoryTestServer).CreateClient();
    }
}
