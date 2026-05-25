using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Encryption;
using Confirmit.CatiSupervisor.Api.Domain.Models;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Services;
using Confirmit.CatiSupervisor.Api.Domain.Services.Dialer;
using Confirmit.CatiSupervisor.Api.Domain.Services.Interviewers;
using Confirmit.CatiSupervisor.Api.Domain.Services.Monitoring;
using Confirmit.CatiSupervisor.Api.Domain.Services.Quota;
using Confirmit.CatiSupervisor.Api.Domain.Services.Reports;
using Confirmit.CatiSupervisor.Api.Domain.Services.Reports.SurveyOverview;
using Confirmit.CatiSupervisor.Api.Domain.Services.Reports.SurveyProductivity;
using Confirmit.CatiSupervisor.Api.Domain.Services.SupervisorAlerts;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.SqlFilterImplementation;
using Confirmit.CatiSupervisor.Api.Domain.Services.WebServices;
using Confirmit.CatiSupervisor.Api.Domain.Services.WebServices.Email;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;
using Confirmit.CatiSupervisor.Api.Infrastructure.AsyncOperations;
using Confirmit.CatiSupervisor.Api.Infrastructure.Authorization;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.CatiSupervisor.Api.Services;
using Confirmit.Hub.Sdk;
using Confirmit.NetCore.Accounts.Sdk;
using Confirmit.NetCore.Authorization;
using Confirmit.NetCore.Cati.Framework;
using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;
using Confirmit.NetCore.Client;
using Confirmit.NetCore.Client.Common;
using Confirmit.NetCore.Identity.Api;
using Confirmit.NetCore.ProjectAuthorization;
using Confirmit.NetCore.SurveyDesign.Sdk;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using Confirmit.NetCore.TaskSystem.Sdk;
using Confirmit.Notification.Sdk;
using Confirmit.Notification.Sdk.V1.Abstract;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;
using Newtonsoft.Json;
using Prometheus;
using Refit;
using System.Collections.Generic;
using Confirmit.RabbitMQ.Client;
using ConfigurationProvider = Confirmit.CatiSupervisor.Api.Infrastructure.ConfigurationProvider;
using IConfigurationProvider = Confirmit.CatiSupervisor.Api.Infrastructure.IConfigurationProvider;

namespace Confirmit.CatiSupervisor.Api
{
    public partial class StartupExtensions
    {
        static partial void UseLocalConfigurationImpl(this IApplicationBuilder builder, IWebHostEnvironment environment)
        {
            builder.UseTokenSwapMiddleware("surveydesign notification accounts hub");
        }

        private const string TrustedSubsystemScope = "api.catisupervisor.read";

        static partial void ConfigureLocalMvcJsonOptionsImpl(this MvcNewtonsoftJsonOptions options)
        {
            options.SerializerSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
            options.SerializerSettings.DefaultValueHandling = DefaultValueHandling.Include;
        }

        private static void UseHttpClientMetricsIfEnabled(this IHttpClientBuilder httpClientBuilder, bool metricsEnabled)
        {
            if (metricsEnabled)
                httpClientBuilder.UseHttpClientMetrics();
        }

        static partial void AddLocalServicesImpl(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMemoryCache();

            services.AddConfirmitAuthorizationServices();

            var metricsEnabled = configuration.GetValue<bool>("Confirmit:Metrics:Enabled");
            services.AddScopedConfirmitClient<Domain.DataAccess.ApiClients.ICompaniesClient>("Confirmit.Accounts.Api", "accounts")
                .UseHttpClientMetricsIfEnabled(metricsEnabled);
            services.AddConfirmitClient<IProjectsClient>("Confirmit.SurveyDesign.Api")
                .UseHttpClientMetricsIfEnabled(metricsEnabled);
            services.AddScopedConfirmitClient<ICatiDialerApiClient>("Confirmit.CatiDialer.Api", "catidialer api.catidialer", retryOnAllMethods: true)
                .UseHttpClientMetricsIfEnabled(metricsEnabled);
            services.AddScopedConfirmitClient<IHubSurveyClient>("Confirmit.Hub.Survey.Api", "hub.survey")
                .UseHttpClientMetricsIfEnabled(metricsEnabled);
            services.AddConfirmitClient<ITaskManagementClient>("taskSystem")
                .UseHttpClientMetricsIfEnabled(metricsEnabled);

            services.AddConfirmitSurveyClient();
            services.AddHubClients();

            services.AddConfirmitClient<INotificationApiClient>(
                "notification",
                refitSettings: new RefitSettings {
                    ContentSerializer = new NewtonsoftJsonContentSerializer(
                        Notification.Sdk.V1.Serialization.Serializer.GetDefaultSerializerSettings)
                }
            );

            services.ConfigureSwaggerGen(options => {
                options.CustomSchemaIds(type => type.ToString());
                options.OperationFilter<SwaggerODataOperationFilter>();
            });

            services.AddConfirmitAuthorization(options =>
            {
                PolicyInitializer.AddAccessCatiSupervisorPolicy(options);
                PolicyInitializer.AddAccessAudioMonitoringSupervisorPolicy(options);
                PolicyInitializer.AddPolicy(options, AuthorizePolicies.AccessInterviewersPolicy, SystemPermissions.SystemCatiSuperviseInterviewers);
                PolicyInitializer.AddPolicy(options, AuthorizePolicies.AccessResourcesPolicy, SystemPermissions.SystemCatiSuperviseResources);
                PolicyInitializer.AddPolicy(options, AuthorizePolicies.AccessReportsPolicy, SystemPermissions.SystemCatiSuperviseReports);
                PolicyInitializer.AddPolicy(options, AuthorizePolicies.AccessSurveysPolicy, SystemPermissions.SystemCatiSuperviseSurveys);
                PolicyInitializer.AddPolicy(options, AuthorizePolicies.AccessSchedulingScriptPolicy, SystemPermissions.SystemCatiSuperviseScheduling);
                PolicyInitializer.AddPolicy(options, AuthorizePolicies.AccessCatiAdministratePolicy, SystemPermissions.SystemCatiAdministrate);
                PolicyInitializer.AddPolicy(options, AuthorizePolicies.SystemAdministratePolicy, SystemPermissions.SystemAdministrate);
                PolicyInitializer.AddPolicy(options, AuthorizePolicies.CheckProjectPermissionPolicy,
                    new CheckProjectPermissionRequirement() {
                        SuperviseCati = true
                    });
                PolicyInitializer.AddPolicy(options, AuthorizePolicies.ReadProjectPolicy,
                    new CheckProjectPermissionRequirement() {
                        SurveyAccessLevel = AccessLevel.Read
                    });
                PolicyInitializer.AddPolicy(options, AuthorizePolicies.AccessDialersPolicy, SystemPermissions.SystemAdministrate);
                PolicyInitializer.AddPolicy(options, AuthorizePolicies.AccessTransferPolicy, SystemPermissions.SystemCatiSuperviseResources);
                PolicyInitializer.AddPolicy(options, AuthorizePolicies.AccessGroupsPolicy, SystemPermissions.SystemCatiSuperviseInterviewers);
                PolicyInitializer.AddPolicy(options, AuthorizePolicies.AccessRecordedPolicy, SystemPermissions.SystemCatiSuperviseRecorded);
                options.AddPolicy(AuthorizePolicies.TrustedSubsystemPolicy, policy => policy.RequireClaim("scope", TrustedSubsystemScope));
                options.AddPolicy(AuthorizePolicies.AccessSettingsPolicy, policy => policy.RequireRole(
                    new List<string>() {
                        SystemPermissions.SystemCatiAdministrate,
                        SystemPermissions.SystemCatiSupervisorAdmin,
                        SystemPermissions.SystemAdministrate,
                        SystemPermissions.AccountRead,
                    }));
            });
            services.AddConfirmitProjectAuthorization();
            //Authorization requirement handlers
            services.AddScoped<IAuthorizationHandler, CheckProjectPermissionHandler>();

            services.AddTransient<IRespondentsQueries, RespondentsQueries>();
            services.AddTransient<ICallCentersProvider, CallCentersProvider>();
            services.AddTransient<IExtendedStatusesQueries, ExtendedStatusesQueries>();
            services.AddTransient<IExtendedStatusesGroupQueries, ExtendedStatusesGroupQueries>();
            services.AddTransient<IUserInfoProvider, UserInfoProvider>();
            services.AddScoped<ISqlConnectionProvider, SqlConnectionProvider>();
            services.AddScoped<IConfigurationProvider, ConfigurationProvider>();
            services.AddScoped<IConfirmitCompanySettingsProvider, ConfirmitCompanySettingsProvider>();
            services.AddScoped<ICompaniesProvider, CompaniesProvider>();

            services.AddScoped<ISupervisorSettingsQueries, SupervisorSettingsQueries>();
            services.AddScoped<ISupervisorSettingsManager, SupervisorSettingsManager>();
            services.AddScoped<InterviewersQueries>();
            services.AddScoped<AssignmentQueries>();
            services.AddScoped<CompanyInstanceQueries>();
            services.AddScoped<DatabaseServerPropertiesProvider>();
            services.AddSingleton<AsyncOperationFactory>();
            services.AddScoped<AsyncOperationService>();
            services.AddScoped<AsyncOperationQueries>();
            services.AddScoped<SurveysQueries>();
            services.AddScoped<AppointmentQueries>();
            services.AddScoped<DialersQueries>();
            services.AddScoped<HubQueries>();
            services.AddScoped<ChangeTrackingQueries>();
            services.AddScoped<HubsSynchronizationService>();
            services.AddScoped<ExternalTransferTelephoneNumberQueries>();
            services.AddScoped<PersonGroupQueries>();
            services.AddScoped<PersonGroupService>();
            services.AddScoped<DialerService>();
            services.AddScoped<TelephonyService>();
            services.AddScoped<IGlobalSearchService, GlobalSearchService>();
            services.AddScoped<InterviewHistoryQueries>();
            services.AddScoped<ITaskQueries, TaskQueries>();
            services.AddScoped<InterviewHistoryService>();
            services.AddScoped<DialerDdiNumbersService>();
            services.AddScoped<SurveyService>();
            services.AddScoped<SurveyAssignmentService>();
            services.AddScoped<CallHistoryService>();
            services.AddScoped<IvrConfigurationService>();
            services.AddScoped<CallHistoryCustomFieldsService>();
            services.AddScoped<InterviewsQueries>();
            services.AddScoped<DialingAttemptsQueries>();
            services.AddScoped<CatiInterviewsQueries>();
            services.AddScoped<CallQueries>();
            services.AddScoped<InterviewService>();
            services.AddScoped<DialingAttemptsService>();
            services.AddScoped<TaskSystemService>();
            services.AddScoped<LinkedInterviewProvider>();
            services.AddScoped<SchedulingScriptService>();
            services.AddScoped<RecordedInterviewsService>();
            services.AddScoped<SupervisorService>();
            services.AddScoped<SettingsService>();
            services.AddScoped<ContentTypeProvider>();
            services.AddScoped<ISchedulingScriptQueries, SchedulingScriptQueries>();
            services.AddScoped<ChatQueries>();
            services.AddScoped<CallHistoryQueries>();
            services.AddScoped<TimezoneQueries>();
            services.AddScoped<SupervisorQueries>();
            services.AddScoped<CallCenterQueries>();
            services.AddScoped<TimezoneManagementService>();
            services.AddTransient<IChatService, ChatService>();
            services.AddScoped<RespondentsSynchronizationService>();
            services.AddScoped<CallManagementOperationsService>();
            services.AddScoped<CallManagementInterviewsService>();
            services.AddScoped<FilteredBatchParametersProvider>();
            services.AddScoped<SurveyOperationsService>();
            services.AddScoped<SurveyDialerSettingsService>();
            services.AddScoped<SearchableFieldsQueries>();
            services.AddScoped<InterviewerSearchableFieldsQueries>();
            services.AddScoped<QuotasQueries>();
            services.AddScoped<QuotaCellsService>();
            services.AddScoped<QuotaBalancingService>();
            services.AddScoped<QuotaClusteringService>();
            services.AddScoped<ReplicationColumnsQueries>();
            services.AddScoped<SupervisorAlertsService>();
            services.AddScoped<SampleStatusSummaryQueries>();
            services.AddScoped<FilterFieldsQueries>();
            services.AddScoped<FiltersQueries>();
            services.AddScoped<SidQueries>();
            services.AddScoped<CallHistoryCustomFieldsQueries>();
            services.AddTransient<IMonitoringService, MonitoringService>();
            services.AddTransient<IAudioMonitoringService, AudioMonitoringService>();
            services.AddTransient<ILiveMonitoringService, LiveMonitoringService>();
            services.AddTransient<MonitoringQueries>();
            services.AddTransient<AudioMonitoringQueries>();
            services.AddTransient<PersonMonitoringQueries>();
            services.AddTransient<RecordedInterviewsQueries>();
            services.AddTransient<CompanyInfoQueries>();
            services.AddTransient<IAlertQueries, AlertQueries>();
            services.AddTransient<UserQueries>();
            services.AddTransient<BlackListQueries>();
            services.AddTransient<QuotasService>();
            services.AddTransient<FiltersService>();
            services.AddTransient<OldFilterService>();           
            services.AddTransient<SampleStatusSummaryService>();
            services.AddTransient<SqlFilterProvider>();
            services.AddTransient<SqlFilterService>();

            services.AddTransient<QuotaStateService>();
            services.AddTransient<QuotaCellsUpdater>();
            services.AddTransient<QuotaDatabaseReader>();
            services.AddTransient<QuotaCellsQueries>();
            services.AddTransient<QuotaBalancingQueries>();
            services.AddTransient<SeQuotaQueries>();
            services.AddTransient<InterviewQuotaCellQuery>();
            services.AddTransient<InterviewQuotaCellService>();
            services.AddTransient<QuotaMatcherBuilder>();
            services.AddTransient<ReplicatedDataQueries>();
            services.AddTransient<BlacklistService>();

            services.AddTransient<BulkCopy>();
            services.AddTransient<BreakTypesQueries>();
            services.AddTransient<IBreakTypesService, BreakTypesService>();

            services.AddScoped<ICatiServerNameProvider, CatiServerNameProvider>();
            services.AddScoped<IVersionsProvider, VersionsProvider>();
            services.AddScoped<ISurveyPermissionManager, SurveyPermissionManager>();
            services.AddScoped<IUserSurveyPermissionQueries, UserSurveyPermissionQueries>();

            services.AddScoped<IDatabaseIdentifierService, DatabaseIdentifierService>();
            services.AddScoped<IDatabaseExpressionService, DatabaseExpressionService>();

            services.AddScoped<IMailSender, ConfirmitAuthoringMailSender>();
            services.AddScoped<IFeedbackMessageComposer, FeedbackMessageComposer>();
            services.AddScoped<IAuthoringService, Domain.Services.WebServices.AuthoringService>();
            services.AddScoped<SupervisorServiceFactory>();
            services.AddScoped(serviceProvider => serviceProvider.GetService<SupervisorServiceFactory>().CreateForCurrentCompany());

            services.AddScoped<InterviewerActivityLogService>();

            //Alert generators
            services.AddScoped<IAlertGenerator, SchedulingErrorAlertGenerator>();
            services.AddScoped<IAlertGenerator, NoCallsAlertGenerator>();
            services.AddScoped<IAlertGenerator, WaitingStateAlertGenerator>();
            services.AddScoped<IAlertGenerator, SelectingStateAlertGenerator>();
            services.AddScoped<IEnvelopeWriter, EnvelopeWriter>();

            //settings
            services.AddScoped<ApplicationSettingsProvider>();

            services.AddScoped<ToggleSettingsProvider>();
            services.AddScoped<VersionSettingsProvider>();
            services.AddScoped<SystemSettingsProvider>();
            services.AddScoped<LoggingSettingsProvider>();
            services.AddScoped<ReportsSettingsProvider>();
            services.AddScoped<MonitoringSettingsProvider>();
            services.AddScoped<ErrorResultsProvider>();
            services.AddScoped<AlertingSettingsProvider>();
            services.AddScoped<CallManagementSettingsProvider>();
            
            services.AddConfirmitAccountsClient();
            services.AddConfirmitTaskSystemClient();

            //services
            services.AddScoped<IProductivityReportTemplateService, ProductivityReportTemplateService>();
            services.AddSingleton<InterviewerProductivityReportColumnInfoProvider>();
            services.AddScoped<InterviewerProductivityReportDataProvider>();
            services.AddScoped<InterviewerProductivityReportService>();
            services.AddScoped<InterviewerProductivityExcelReportService>();
            services.AddScoped<IInterviewerConcurrencyReportService, InterviewerConcurrencyReportService>();
            services.AddScoped<SurveyOverviewReportDataProvider>();
            services.AddScoped<SurveyOverviewReportService>();
            services.AddScoped<SurveyOverviewExcelReportService>();
            services.AddScoped<SurveyProductivityReportDataProvider>();
            services.AddScoped<SurveyProductivityReportService>();
            services.AddScoped<SurveyProductivityExcelReportService>();
            services.AddScoped<SurveyVariablesFilterService>();
            services.AddScoped<ICompanyInstanceManager, CompanyInstanceManager>();
            services.AddScoped<IExternalTransferTelephoneNumberService, ExternalTransferTelephoneNumberService>();
            services.AddScoped<IMessageBrokerService, MessageBrokerService>();
            services.AddScoped<SqlTableUpdatedMessagePublisher>();
            services.AddScoped<SearchableFieldsService>();
            services.AddScoped<SurveyQuestionService>();
            services.AddScoped<TimeService>();
            services.AddScoped<TimeRepresentationService>();
            services.AddScoped<FileResponseProvider>();
            
            //DbContexts
            services.AddScoped<CatiDatabaseContextProvider>();
            services.AddScoped<CatiDatabaseContext>(provider => provider.GetRequiredService<CatiDatabaseContextProvider>().GetDbContext());

            //encryption
            services.Configure<MachineKeyConfig>(o =>
            {
                o.DecryptionKey = "FFEE834B2BB87C08D5CA27C65E0F2512B8EC3F0F3DAE0AFB";
                o.ValidationKey = "DFD06FF3058574D6A2E7B592E33A80EDE007E596EE8A1754CC68ECE5B44EA9A8A7ABC3C53F0EA8BD90B26AE301977609F142578EF3EB1E05A592C92F354E3341";
                o.Validation = "SHA1";
            });

            //encryption
            services.Configure<MachineKeyConfig>(o =>
            {
                o.DecryptionKey = "FFEE834B2BB87C08D5CA27C65E0F2512B8EC3F0F3DAE0AFB";
                o.ValidationKey = "DFD06FF3058574D6A2E7B592E33A80EDE007E596EE8A1754CC68ECE5B44EA9A8A7ABC3C53F0EA8BD90B26AE301977609F142578EF3EB1E05A592C92F354E3341";
                o.Validation = "SHA1";
            });

            services.AddSingleton<IMachineKeyEncryptor, MachineKeyEncryptor>();

            services.AddSingleton(sp => GetEdmModel());

            // Appsettings
            services.Configure<UrlSettingsProvider>(configuration.GetSection("Confirmit:ServiceUrlOverrides"));

            RegisterCatiFrameworkServices(services);

            MessageBrokerService.Register(services);
        }

        private static IEdmModel GetEdmModel()
        {
            var builder = new ODataConventionModelBuilder();
            builder.EntitySet<RecordedInterview>("RecordedInterview");
            builder.EntitySet<CallHistory>("CallHistory");
            builder.EntitySet<SurveysListItem>("SurveysListItem");
            builder.EntitySet<InterviewsListItemOdata>("InterviewsListItemOdata");
            builder.EntitySet<InterviewersListItem>("InterviewersListItem");
            builder.EntitySet<PersonGroupInfo>("PersonGroupInfo");
            builder.EntitySet<SynchronizedHubDto>("SynchronizedHubDto");
            builder.EntitySet<SurveyOverviewReportItem>("SurveyOverviewReportItem");
            builder.EntitySet<SurveyProductivityReportItem>("SurveyProductivityReportItem");
            builder.EntitySet<InterviewerProductivityReportItem>("InterviewerProductivityReportItem");
            builder.EntitySet<SurveyAssignmentListItem>("SurveyAssignmentItem");
            builder.EntitySet<QuotaCellWithAggregatedData>("QuotaCell");
            builder.EnableLowerCamelCase();

            return builder.GetEdmModel();
        }

        static partial void AddLocalMvcImpl(this IMvcBuilder builder, IConfiguration configuration)
        {
            builder.Services.AddMvc(options => { options.Filters.Add(new ExceptionFilter()); });
        }

        private static void RegisterCatiFrameworkServices(IServiceCollection services)
        {
            services.AddScoped<IUserInfo, UserInfoProvider>();
            CatiFrameworkBootstrapper.RegisterServices(services);
            services.AddHostedService<InitializerRunner>();
        }
    }
}
