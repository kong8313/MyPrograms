using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Security.Principal;
using Confirmit.CatiInterviewer.Api.Controllers;
using Confirmit.CatiInterviewer.Api.DAL;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.xUnitTests.Logger;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;
using Confirmit.CatiInterviewer.Api.xUnitTests.Mocks.Dialer;
using Confirmit.CatiInterviewer.Api.xUnitTests.Tools;
using Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Tools;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Confirmit.NetCore.Cati.Framework.Services;
using Confirmit.NetCore.Common;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;
using TestContext = Confirmit.NetCore.Cati.TestFramework.TestContext;

namespace Confirmit.CatiInterviewer.Api.xUnitTests
{
    public static class TestContextExtensions
    {
        public static void AddMemorySingleton<TContract, TImplementation>(this IServiceCollection services)
            where TContract : class where TImplementation : class, TContract
        {
            services
                .AddSingleton<TContract, TImplementation>()
                .AddSingleton(sp => sp.GetService<TContract>() as TImplementation);
            services.AddMemoryCache();
        }

        public static TestConsole GetConsole(this ServiceProvider serviceProvider, string personTag)
        {
            return new TestConsole(serviceProvider, personTag);
        }

        public static DialerSimulator GetDialerSimulator(this ServiceProvider serviceProvider)
        {
            return serviceProvider.GetService<DialerSimulator>();
        }

        public static FrozenTimeService GetFrozenTimeService(this ServiceProvider serviceProvider, string utcNow = null)
        {
            var service = serviceProvider.GetService<FrozenTimeService>();

            if (utcNow != null)
            {
                service.SetUtcNow(utcNow);
            }

            return service;
        }

        public static DialerSimulator Configure(this DialerSimulator simulator, Action<DialerSimulator> configurator)
        {
            configurator(simulator);

            return simulator;
        }

        public static TestContext GetContext(this ServiceProvider serviceProvider)
        {
            return serviceProvider.GetService<TestContext>();
        }

        public static TestFormatter GetFormatter(this ServiceProvider serviceProvider)
        {
            return serviceProvider.GetService<TestFormatter>();
        }

        public static ServiceCollection InitializeServiceLocator(this TestContext context,
            ITestOutputHelper outputHelper)
        {
            var services = new ServiceCollection();

            var config = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .AddJsonFile("appsettings.UnitTests.json")
                .Build();

            services.AddLocalServices(config);
            services.AddLogging(builder =>
           {
               builder.AddDebug().AddXUnit(outputHelper);
           });

            services.AddSingleton<IConfiguration>(config);
            services.AddMemorySingleton<IConfirmitConfigurationService, MemoryConfirmitConfigurationService>();
            services.AddSingleton(context);
            services.AddMemorySingleton<IHttpContextAccessor, MemoryHttpContextAccessor>();
            services.AddMemorySingleton<IAuthoringService, MemoryAuthoringService>();
            services.AddMemorySingleton<ILanguageService, MemoryLanguageService>();
            services.AddMemorySingleton<ICompanyQueries, MemoryCompanyQueries>();
            services.AddMemorySingleton<IPersonQueries, MemoryPersonQueries>();
            services.AddMemorySingleton<IRecordingQueries, MemoryRecordingQueries>();
            services.AddMemorySingleton<ILoginGroupQueries, MemoryLoginGroupQueries>();
            services.AddMemorySingleton<ISystemSettingsCache, MemorySystemSettingsCache>();
            services.AddMemorySingleton<ISqlConnectionProvider, MemorySqlConnectionProvider>();
            services.AddMemorySingleton<ITaskQueries, MemoryTaskQueries>();
            services.AddMemorySingleton<IMultimodeServiceFactory, MemoryMultimodeServiceFactory>();
            services.AddMemorySingleton<ITelephonyManagementService, MemoryTelephonyManagementService>();
            services.AddMemorySingleton<ISupervisorService, MemorySupervisorService>();
            services.AddSingleton<MemoryMultimodeManagementService>();
            services.AddMemorySingleton<IInterviewQueries, MemoryInterviewQueries>();
            services.AddMemorySingleton<IHistoryCustomFieldsQueries, MemoryHistoryCustomFieldsQueries>();
            services.AddMemorySingleton<ICallQueries, MemoryCallQueries>();
            services.AddMemorySingleton<ICallTransferQueries, MemoryCallTransferQueries>();
            services.AddMemorySingleton<ISurveyLinksService, MemorySurveyLinksService>();
            services.AddMemorySingleton<ICatiDialerClient, MemoryCatiDialerClient>();
            services.AddMemorySingleton<ILookupCallQueries, MemoryLookupCallQueries>();
            services.AddMemorySingleton<ISurveyQueries, MemorySurveyQueries>();
            services.AddMemorySingleton<ITimezoneService, FrozenTimezoneService>();
            services.AddMemorySingleton< ITimezoneQueries, FrozenITimezoneQueries>();
            services.AddMemorySingleton<IRespondentsService, MemoryRespondentsService>();
            services.AddMemorySingleton<IIvrSettingsQueries, MemoryIvrSettingsQueries>();
            services.AddMemorySingleton<IVoiceXmlService, MemoryVoiceXmlService>();
            services.AddTransient<NotificationsController>();
            services.AddMemorySingleton<IInterviewListService, MemoryInterviewListService>();
            services.AddTransient<ConsolesController>();
            services.AddTransient<AppointmentController>();
            services.AddTransient<NotificationsConsoleController>();
            services.AddTransient<DialerNotificationsController>();
            services.AddTransient<TransferController>();
            services.AddTransient<ChatsController>();
            services.AddMemorySingleton<IBlacklistQueries, MemoryBlacklistQueries>();
            services.AddMemorySingleton<IAudioMonitoringQueries, MemoryAudioMonitoringQueries>();

            services.AddMemorySingleton<IAppointmentQueries, MemoryAppointmentQueries>();
            services.AddMemorySingleton<IMessagesQueries, MemoryMessagesQueries>();
            services.AddMemorySingleton<IMessageBrokerService, MemoryMessageBrokerService>();
            services.AddMemorySingleton<IBreakTypeQueries, MemoryBreakTypeQueries>();
            services.AddMemorySingleton<ITimeService, FrozenTimeService>();
            services.AddMemorySingleton<IDialerService, MemoryDialerService>();
            services.AddMemorySingleton<IDialerQueries, MemoryDialerQueries>();
            services.AddMemorySingleton<IHistoryService, HistoryService>();
            services.AddMemorySingleton<IInterviewHistoryQueries, MemoryInterviewHistoryQueries>();
            services.AddMemorySingleton<ITimeBreaksHistoryQueries, MemoryTimeBreaksHistoryQueries>();
            services.AddMemorySingleton<IPersonSessionHistoryQueries, MemoryPersonSessionHistoryQueries>();
            services.AddMemorySingleton<IConfirmitScopeContext, MemoryConfirmitScopeContext>();
            services.AddMemorySingleton<ICallCenterQueries, MemoryCallCenterQueries>();
            services.AddMemorySingleton<IActiveDialQueries, MemoryActiveDialQueries>();
            services.AddMemorySingleton<IMonitoringQueries, MemoryMonitoringQueries>();
            services.AddMemorySingleton<IRespondentQueries, MemoryRespondentQueries>();
            services.AddMemorySingleton<ISurveyLinksClient, MemorySurveyLinksClient>();
            services.AddSingleton<SubscribableTaskExecutorDecorator>();
            services.AddSingleton<DialerSimulator>();
            services.AddSingleton<ICompanyNameProvider, CompanyNameProviderStub>();
            services.Decorate<ITaskExecutor, SubscribableTaskExecutorDecorator>();
            services.AddSingleton<TestFormatter>();

            return services;
        }

        public static ServiceProvider InitializeServices(this TestContext context, ITestOutputHelper outputHelper)
        {
            var serviceProvider = context.InitializeServiceLocator(outputHelper).BuildServiceProvider();

            //need to resolve to initialize internal collections of interviews and calls
            serviceProvider.GetService<IInterviewQueries>();

            return serviceProvider;
        }

        public static T GetLocalService<T>(this ServiceProvider serviceProvider)
        {
            return serviceProvider.GetService<T>();
        }

        public static T GetAuthorizedService<T>(this ServiceProvider serviceProvider, string personTag) where T : ControllerBase
        {
            var controller = serviceProvider.GetService<T>();
            var context = serviceProvider.GetService<TestContext>();

            var person = context.Persons[personTag];
            var companyId = context.Company.Id;
            var personId = person.Id;


            var user = new GenericPrincipal(new ClaimsIdentity(person.Data.Name), new string[] { });
            controller.ControllerContext.HttpContext = new DefaultHttpContext { User = user };

            var claims = new ClaimsIdentity(new List<Claim>
            {
                new Claim("cid", companyId.ToString()),
                new Claim("pid", personId.ToString())
            });
            controller.User.AddIdentity(claims);

            return controller;
        }
    }
}
