using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework;
using Confirmit.NetCore.Cati.Management.Sdk;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders.Common;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.IntegrationTestFramework.Fixtures;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder
{
    public static class TestDataExtensions
    {
        public static async Task<TestContext> CreateAsync(this TestData data, FixtureBase fixture)
        {
            AdjustCompanyName(data, fixture);

            var userContext = await GetAdminUserContextInTestCompanyAsync(fixture, data.Company.Name);

            using (var scope = fixture.CreateScope(userContext))
            {
                var builder = await TestBuilder.Create(scope, userContext, data.Company.Name);
                var context = new TestContext { Company = new CompanyRef(builder.CompanyId, data.Company) };

                await scope.GetService<MultimodeInstanceService>().CreateCompanyInCatiIfNeededAsync(builder.CompanyId, data.Company);

                await DeleteAllDialer(builder);

                await builder.SupervisorApi.SetSetting("Dialer.DialerType", data.Dialers.Length > 0 ? "Generic" : "NoDialler");
                await builder.SupervisorApi.SetSetting("Toggle.BBCC.EnableCallTransfer", "True");
                await builder.SupervisorApi.SetSetting("Toggle.EnableInternalTransfer", "True");
                await builder.SupervisorApi.SetSetting("Toggle.EnableExternalTransfer", "True");

                foreach (var systemSetting in data.SystemSettings)
                {
                    await builder.SupervisorApi.SetSetting(systemSetting.Key, systemSetting.Value?.ToString());
                }

                var objectBuilders = new List<IObjectBuilder>();

                objectBuilders.AddRange(data.Dialers.Select(x => new DialerBuilder(builder, context, x)));
                objectBuilders.AddRange(data.CallCenters.Select(x => new CallCenterBuilder(builder, context, x)));
                objectBuilders.AddRange(data.Persons.Select(x => new PersonBuilder(builder, context, x)));
                objectBuilders.AddRange(data.SchedulingScripts.Select(x => new SchedulingScriptBuilder(builder, context, x)));
                objectBuilders.AddRange(data.ExternalNumbers.Select(x => new ExternalNumberBuilder(builder, context, x)));
                objectBuilders.AddRange(data.PersonGroups.Select(x => new PersonGroupBuilder(builder, context, x)));
                objectBuilders.AddRange(data.Messages.Select(x => new MessageBuilder(builder, context, x)));
                await Task.WhenAll(objectBuilders.Select(x => x.CreateAsync()));

                var surveysObjectBuilders = new List<IObjectBuilder>();
                surveysObjectBuilders.AddRange(data.Surveys.Select(x => new SurveyBuilder(builder, context, x)));
                await Task.WhenAll(surveysObjectBuilders.Select(x => x.CreateAsync()));
                
                await Task.WhenAll(objectBuilders.Select(x => x.SetupAsync()));
                await Task.WhenAll(surveysObjectBuilders.Select(x => x.SetupAsync()));
                
                var blackListObjectBuilders = data.BlacklistItems.Select(x => new BlacklistBuilder(builder, context, x));
                await Task.WhenAll(blackListObjectBuilders.Select(x => x.CreateAsync()));

                return context;
            }
        }

        public static void Initialize(IServiceCollection services)
        {
            var configBuilder = new ConfigurationBuilder().AddJsonFile("appsettings.json");
            if (Environment.GetEnvironmentVariable("Confirmit__ContainerEnvironment") == "true")
            {
                configBuilder.AddJsonFile("appsettings.kuber.json");
            }

            var configuration = configBuilder.Build();
            services.AddSingleton<IConfiguration>(configuration);

            if (CatiWebServices.IsCatiInContainer)
            {
                services.AddConfirmitClient<ICatiSupervisorClient>("Confirmit.CatiSupervisor.Api");
            }
            else
            {
                var multimodeWebServiceUrl = new Uri(CatiWebServices.MultimodeWebServiceURL);
                var authority = multimodeWebServiceUrl.GetComponents(UriComponents.SchemeAndServer, UriFormat.Unescaped);
                services.AddConfirmitClient<ICatiSupervisorClient>(new Uri(authority + "/api/catisupervisor"));
            }

            services.AddConfirmitClient<IRespondentsClient>("Confirmit.Respondents.Service");

            services.AddScoped<MultimodeInstanceService>();
            services.AddScoped<CatiWebServices>();
            services.AddScoped<RespondentService>();
            services.AddScoped<CatiManagementClient>();
            services.AddScoped<TestContextProvider>();
            services.AddScoped<TestContext>(x => x.GetService<TestContextProvider>().Context);
            services.AddScoped<DialerService>();
            //Services from CatiFramework
            CatiFrameworkBootstrapper.RegisterServices(services);
        }

        public static async Task<IUserContext> GetAdminUserContextInTestCompanyAsync(FixtureBase fixture, string companyName)
        {
            using (var scope = fixture.CreateScope(await fixture.GetAdminContextAsync()))
            {
                var client = scope.GetTestClient();

                var testAdmin = await client.CreateAdminUserAsync(companyName);
                var adminContext = await fixture.GetUserContextAsync(testAdmin);
                return adminContext;
            }
        }

        private static async Task DeleteAllDialer(TestBuilder builder)
        {
            var dialers = await builder.SupervisorApi.GetAllDialers();

            foreach (var dialer in dialers)
            {
                await builder.SupervisorApi.DeleteDialer(dialer.Id);
            }

            var ddiNumbers = await builder.SupervisorApi.GetAllDdiNumbers();

            foreach (var ddiNumber in ddiNumbers)
            {
                await builder.SupervisorApi.DeleteDialerDdiNumber(ddiNumber.TelephoneNumber);
            }
        }
        
        private static void AdjustCompanyName(TestData data, FixtureBase fixture)
        {
            var configuration = fixture.ServiceProvider.GetService<IConfiguration>();
            data.Company.Name = Converter.AdjustCompanyName(configuration, data.Company.Name);
        }
    }
}