using System.Linq;
using Confirmit.NetCore.Cati.Framework;
using Confirmit.CatiInterviewer.Api.Authorization;
using Confirmit.CatiInterviewer.Api.Common;
using Confirmit.CatiInterviewer.Api.DAL;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Logging;
using Confirmit.CatiInterviewer.Api.Providers;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.Api.Services.ActivityLogging;
using Confirmit.CatiInterviewer.Api.Services.Factories;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.MessageBroker;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using Confirmit.CatiInterviewer.Api.VoiceXml;
using Confirmit.CatiInterviewer.Api.VoiceXml.Utils;
using Confirmit.NetCore.Authorization;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Confirmit.CatiInterviewer.WorkflowEngine.Encryption;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Services;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.Common;
using Logging;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MultimideManagmentService;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SupervisorService;
using Confirmit.CatiInterviewer.Api.Services.HealthChecks;
using OpenTelemetry.Metrics;
using Confirmit.NetCore.Client.Common;

namespace Confirmit.CatiInterviewer.Api
{
    public partial class StartupExtensions
    {
        static partial void AddLocalServicesImpl(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddConfirmitAuthorizationServices();
            services.AddScopedConfirmitClient<IRespondentsServiceClient>("Confirmit.Respondents.Service", "api.respondents.read api.companies.read api.projects.read api.respondents.write api.projects.write", true);
            services.AddScopedConfirmitClient<ISurveyLinksClient>("Confirmit.SurveyLinks.Service",
                "surveylinks api.surveylinks.read", true);
            services.AddScopedConfirmitClient<ICatiDialerClient>("Confirmit.CatiDialer.Api", "catidialer api.catidialer", true);
            services.AddScopedConfirmitClient<IConfigurationClient>("system-configuration", "api.configuration.read configuration", true);

            var confirmitScopeContextDescriptor = services.FirstOrDefault(descriptor => descriptor.ServiceType == typeof(IConfirmitScopeContext));
            services.Remove(confirmitScopeContextDescriptor);
            services.AddSingleton<IConfirmitScopeContext, AsyncScopeContext>();

            // Providers
            services.AddSingleton<ISqlConnectionProvider, SqlConnectionProvider>();
            services.AddSingleton<ICustomLogFieldsProvider, CatiLogFieldsProvider>();

            services.AddHttpContextAccessor();

            //Services from CatiFramework
            CatiFrameworkBootstrapper.RegisterServices(services);

            // Services
            services.AddSingleton<AuthService>()
                .AddSingleton<PasswordManager>()
                .AddSingleton<AuthSettingsProvider>()
                .AddSingleton<PasswordSettingsProvider>()
                .AddSingleton<InterviewingSettingsProvider>()
                .AddSingleton<MessagingSettingsProvider>()
                .AddSingleton<IToggleSettingsProvider, ToggleSettingsProvider>()
                .AddSingleton<JwtTokenService>()
                .AddSingleton<LicenseService>()
                .AddSingleton<LoginAttemptManager>()
                .AddSingleton<PasswordValidator>()
                .AddSingleton<ConsoleStateService>()
                .AddSingleton<NotificationService>()
                .AddSingleton<TimezoneDataService>()
                .AddSingleton<IConfirmitConfigurationService, ConfirmitConfigurationService>()
                .AddSingleton<ISupervisorService, supervisorServiceClient>()
                .AddSingleton<IMultimodeManagementService, ManagementServiceClient>()
                .AddSingleton<DomainProvider>()
                .AddSingleton<IInterviewListService, InterviewListService>()
                .AddSingleton<IPerformanceMetricsSettingsProvider, PerformanceMetricsSettingsProvider>()
                .AddSingleton<IRabbitMqConnectionProvider, RabbitMqConnectionProvider>()
                .AddSingleton<IRabbitMqMessagePublisher, RabbitMqMessagePublisher>()
                .AddSingleton<IInterviewingMetricsService, InterviewingMetricsService>()
                .AddSingleton<IPerformanceMetricsService, PerformanceMetricsService>()
                .AddSingleton<SurveyMetadataService>()
                .AddSingleton<RespondentVariablesService>()
                .AddSingleton<IActivityLogService, ActivityLogService>()
                .AddSingleton<WorkflowEngine.Interfaces.IActivityLogger, ActivityLogger>()
                .AddSingleton<ActivityLoggerHelper>();

            
            services.AddSingleton<IAuthoringService, Services.AuthoringService>()
                    .AddSingleton<ISurveyLinksService, SurveyLinksService>()
                    .AddSingleton<IRespondentsService, RespondentsService>();

            services.AddSingleton<RefitRetryCaller>();
            services.AddSingleton<WebServiceRetryCaller>();
            services.AddSingleton<HttpRetryCaller>();
            services.AddSingleton<DatabaseRetryCaller>();

            services.AddSingleton<IAuthorizationHandler, AuthorizedInterviewerRequirementHandler>();

            // Services.Factories
            services.AddSingleton<IMultimodeServiceFactory, MultimodeServiceFactory>();

            // DAL
            services.AddSingleton<ICompanyQueries, CompanyQueries>()
                .AddSingleton<IPersonQueries, PersonQueries>()
                .AddSingleton<ITaskQueries, TaskQueries>()
                .AddSingleton<ILookupCallQueries, LookupCallQueries>()
                .AddSingleton<IQuotaClusteringQueries, QuotaClusteringQueries>()
                .AddSingleton<ILoginGroupQueries, LoginGroupQueries>()
                .AddSingleton<IInterviewQueries, InterviewQueries>()
                .AddSingleton<ICallQueries, CallQueries>()
                .AddSingleton<ICallTransferQueries, CallTransferQueries>()
                .AddSingleton<IMessagesQueries, MessagesQueries>()
                .AddSingleton<ISurveyQueries, SurveyQueries>()
                .AddSingleton<IAppointmentQueries, AppointmentQueries>()
                .AddSingleton<IInterviewHistoryQueries, InterviewHistoryQueries>()
                .AddSingleton<ITimeBreaksHistoryQueries, TimeBreaksHistoryQueries>()
                .AddSingleton<IPersonSessionHistoryQueries, PersonSessionHistoryQueries>()
                .AddSingleton<IBreakTypeQueries, BreakTypeQueries>()
                .AddSingleton<IRecordingQueries, RecordingQueries>()
                .AddSingleton<IMonitoringQueries, MonitoringQueries>()
                .AddSingleton<IReplicationColumnQueries, ReplicationColumnQueries>()
                .AddSingleton<ISearchableFieldsQueries, SearchableFieldsQueries>()
                .AddSingleton<IActiveDialQueries, ActiveDialQueries>()
                .AddSingleton<ICallCenterQueries, CallCenterQueries>()
                .AddSingleton<IDialerQueries, DialerQueries>()
                .AddSingleton<IBlacklistQueries, BlackListQueries>()
                .AddSingleton<IAudioMonitoringQueries, AudioMonitoringQueries>()
                .AddSingleton<ITimezoneQueries, TimezoneQueries>()
                .AddSingleton<IIvrSettingsQueries, IvrSettingsQueries>()
                .AddSingleton<IActivityLogQueries, ActivityLogQueries>()
                .AddSingleton<IVoiceXmlService, VoiceXmlService>()
                .AddSingleton<ISurveyHandler, SurveyHandler>()
                .AddSingleton<IVoiceXmlGenerator, VoiceXmlGenerator>()
                .AddSingleton<ISurveyExtraDataSource, SurveyExtraDataSource>()
                .AddSingleton<IQuestionHiddenHtmlParser, QuestionHiddenHtmlParser>()
                .AddSingleton<IAudioUrlFactory, AudioUrlFactory>()
                .AddSingleton<ICustomerCrypticFolder, CustomerCrypticFolder>()
                .AddSingleton<IRemoteFile, RemoteFile>()
                .AddSingleton<IRespondentQueries, RespondentQueries>()
                .AddSingleton<IResponseQueries, ResponseQueries>()
                .AddSingleton<IHistoryCustomFieldsQueries, HistoryCustomFieldsQueries>();

            // Workflow engine
            services.AddSingleton<DispatcherFactory>()
                    .AddSingleton<IPersonService, PersonService>()
                    .AddSingleton<IDialerService, DialerService>()
                    .AddSingleton<ISurveyService, SurveyService>()
                    .AddSingleton<ILanguageService, LanguageService>()
                    .AddSingleton<SurveyService>()
                    .AddSingleton<IInterviewService, InterviewService>()
                    .AddSingleton<IHistoryService, HistoryService>()
                    .AddSingleton<IRecordingService, RecordingService>()
                    .AddSingleton<IEventService, RecordingService>()
                    .AddSingleton<IHistoryCustomFieldsService, HistoryCustomFieldsService>()
                    .AddSingleton<IConfigurationService, ConfigurationService>()
                    .AddSingleton<IConsoleStateReducer, ConsoleStateReducer>()
                        .Decorate<IConsoleStateReducer, ConsoleStateReducerNotificationPublishedDecorator>()
                    .AddSingleton<IMessageBrokerService, MessageBrokerService>()
                    .AddSingleton<ITaskExecutor, AwaitableTaskExecutor>()
                    .AddSingleton<AppointmentService>()
                    .AddSingleton<ITimeService, TimeService>()
                    .AddSingleton<ITelephonyService, TelephonyService>()
                    .AddSingleton<IActiveDialService, ActiveDialService>()
                    .AddSingleton<ICallCenterService, CallCenterService>()
                    .AddSingleton<IMessageService, MessageService>()
                    .AddSingleton<ICallTransferService, CallTransferService>()
                    .AddSingleton<IAudioMonitoringService, AudioMonitoringService>()
                    .AddSingleton<IIvrService, IvrService>()
                    .AddSingleton<IMachineKeyEncryptor, MachineKeyEncryptor>()
                    .AddSingleton<IIvrSettingsService, IvrSettingsService>()
                    .AddSingleton<IIvrVariablesProvider, IvrVariablesProvider>();

            // Bulk publish messages every N ms
            services.AddHostedService<MessageBrokerPublishService>();

            // Bulk publish activity logs every N seconds
            services.AddHostedService<ActivityLogPublishService>();

            // Notifies task executor that app shutdown has been started,
            // postponing shutdown until all scheduled and running tasks are completed.
            services.AddHostedService<AwaitableTaskExecutor>();

            // Write current version to CATI database at the app start
            services.AddHostedService<ApplicationVersionInitializer>();

            services.AddHostedService<MessageBrokerHeartbeatService>();

            // Auth policies
            services.AddAuthorization(options =>
            {
                options.AddPolicy("CatiInterviewerPolicy", policy => policy.Requirements.Add(new AuthorizedInterviewerRequirement()));
                options.AddPolicy("TrustedSubsystemPolicy",
                    policy => policy.RequireClaim("scope", "api.catiinterviewer.write"));
            });

            // Appsettings
            if (configuration != null)
            {
                services.Configure<UrlSettingsProvider>(configuration.GetSection("Confirmit:ServiceUrlOverrides"));
                services.Configure<ActivityLogSettings>(configuration.GetSection("ActivityLog"));
            }
            
            //encryption
            services.Configure<MachineKeyConfig>(o =>
            {
                o.DecryptionKey = "FFEE834B2BB87C08D5CA27C65E0F2512B8EC3F0F3DAE0AFB";
                o.ValidationKey = "DFD06FF3058574D6A2E7B592E33A80EDE007E596EE8A1754CC68ECE5B44EA9A8A7ABC3C53F0EA8BD90B26AE301977609F142578EF3EB1E05A592C92F354E3341";
                o.Validation = "SHA1";
            });
        }

        static partial void ConfigureLocalMvcJsonOptionsImpl(this MvcNewtonsoftJsonOptions options)
        {
            options.SerializerSettings.DefaultValueHandling = DefaultValueHandling.Include;
            options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
            options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver()
            {
                NamingStrategy = new CamelCaseNamingStrategy()
                {
                    ProcessDictionaryKeys = false
                }
            };
        }

        static partial void AddLocalMvcImpl(this IMvcBuilder builder, IConfiguration configuration)
        {
            builder.Services.AddMvc(options => { options.Filters.Add(new ExceptionLoggerFilter()); });
        }

        static partial void ConfigureHealthChecksImpl(this IHealthChecksBuilder builder)
        {
            // Fail liveness if the message publish loop appears deadlocked (no iteration completed for 5 minutes).
            // This does NOT trigger on RabbitMQ being unavailable — only on the publish loop being stuck.
            builder.AddCheck<PublishLoopHealthCheck>("publish_loop_liveness", tags: ["live"]);
            
            // Fail readiness if no database connection can be established. It will block traffic to the API until a connection can be made.
            builder.AddSqlServer(DbLib.GetCatiDefaultConnectInfo().GetConnectStringWithDatabase(), tags: ["ready"]);
        }

        static partial void AddLocalMetersImpl(this MeterProviderBuilder builder)
        {
            builder.AddMeter(InterviewingMetrics.Meter.Name);
        }
    }
}
