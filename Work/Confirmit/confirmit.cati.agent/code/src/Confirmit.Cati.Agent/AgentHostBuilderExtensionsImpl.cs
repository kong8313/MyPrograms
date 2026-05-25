using System;
using System.Threading;
using Confirmit.Cati.Agent.BackgroundTasks;
using Confirmit.Cati.Agent.Domain;
using Confirmit.Cati.Agent.Domain.DataAccess.ApiClients;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.Cati.Agent.Domain.Services;
using Confirmit.Cati.Agent.Handlers.CompanyAddonsChanged;
using Confirmit.Cati.Agent.Handlers.DeleteCompany;
using Confirmit.Cati.Agent.Handlers.ReviewSessionStatusChanged;
using Confirmit.Cati.Agent.Infrastructure;
using Confirmit.Cati.Agent.Infrastructure.Settings;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;
using Confirmit.Hub.Sdk;
using Confirmit.NetCore.Accounts.Sdk;
using Confirmit.NetCore.Cati.Framework;
using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;
using Confirmit.NetCore.Client;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Confirmit.NetCore.Cati.Framework.Services;
using Confirmit.NetCore.TaskSystem.Sdk;
using Prometheus;
using Confirmit.RabbitMQ.Client;

namespace Confirmit.Cati.Agent
{
    public static partial class AgentHostBuilderExtensions
    {
        private static void UseHttpClientMetricsIfEnabled(this IHttpClientBuilder httpClientBuilder, bool metricsEnabled)
        {
            if (metricsEnabled)
                httpClientBuilder.UseHttpClientMetrics();
        }

        static partial void AddLocalServicesImpl(this IServiceCollection services, HostBuilderContext hostContext)
        {
            var threads = Environment.ProcessorCount * 32;
            ThreadPool.SetMinThreads(threads, threads);
            
            services.AddMemoryCache();
            services.AddScoped<IUserInfo, UserInfoStub>();
            //Services from CatiFramework
            CatiFrameworkBootstrapper.RegisterServices(services);
            
            services.AddHubClients();
            services.AddConfirmitTaskSystemClient();

            services.AddActAsConfirmitAccountsClient();

            var metricsEnabled = bool.Parse(hostContext.Configuration["Confirmit:Metrics:Enabled"]);
            services.AddConfirmitClient<ICatiSupervisorClient>("Confirmit.CatiSupervisor.Api").UseHttpClientMetricsIfEnabled(metricsEnabled);
            services.AddConfirmitClient<IFeatureToggleClient>("metaData").UseHttpClientMetricsIfEnabled(metricsEnabled);
            services.AddConfirmitClient<ITaskManagementClient>("taskSystem")
                .UseHttpClientMetricsIfEnabled(metricsEnabled);

            services.AddScoped<ISqlConnectionProvider, SqlConnectionProvider>();
            services.AddScoped<ToggleSettingsProvider>();
            services.AddScoped<QuotaBalancingSettingsProvider>();
            services.AddScoped<AppointmentAlertSettingsProvider>();
            services.AddScoped<BackgroundTasksSettingsProvider>();
            services.AddScoped<ICatiAvailabilityChecker, CatiAvailabilityChecker>();
            services.AddScoped<ICompanySynchronizationService, CompanySynchronizationService>();
            services.AddScoped<ISupervisorNotificationService, SupervisorNotificationService>();
            services.AddScoped<IWaitingService, WaitingService>();
            services.AddScoped<IQuotaBalancingService, QuotaBalancingService>();
            services.AddScoped<ReviewerService>();
            services.AddScoped<CompanyNameProvider>();

            services.AddScoped<ICompanyQueries, CompanyQueries>();
            services.AddScoped<IDatabaseAppLockQueries, DatabaseAppLockQueries>();
            services.AddScoped<IDatabaseLockManager, DatabaseLockManager>();
            services.AddScoped<IBackgroundTasksSettingsProvider, BackgroundTasksSettingsProvider>();
            services.AddScoped<InterviewerPerformanceQueries>();
            services.AddScoped<AlertQueries>();
            services.AddScoped<SurveyQueries>();
            services.AddScoped<SurveyQuotaCellQueries>();
            services.AddScoped<QuotaBalancingQueries>();
            services.AddScoped<AggregatedSurveyQueries>();
            services.AddScoped<PromotionHistoryQueries>();
            services.AddScoped<ContextInfoQueries>();
            services.AddScoped<GetMaxAndMinFilledCellsQueries>();
            services.AddScoped<ReviewerQueries>();
            services.AddScoped<CompanyQueries>();
            services.AddScoped<MetricQueries>();

            services.AddScoped<BackgroundTasksManager>();
            services.AddScoped<CompanySynchronizationBackgroundTask>();
            services.AddScoped<AggregateInterviewerPerformanceBackgroundTask>();
            services.AddScoped<QuotaBalancingBackgroundTask>();
            services.AddScoped<SmartHubSynchronizationBackgroundTask>();
            services.AddScoped<AlertBackgroundTask>();
            services.AddScoped<AppointmentAlertBackgroundTask>();
            services.AddScoped<AlertNotificationBackgroundTask>();
            services.AddScoped<MetricsLoggerBackgroundTask>();
            services.AddScoped<BackgroundTaskManagerBackgroundTask>();
            
            services.AddScoped<IHubSynchronizationService, HubSynchronizationService>();
            
            services.AddSingleton<IProcessAndEnvironmentInfo, ProcessAndEnvironmentInfo>();
            services.AddSingleton<CompanyEvents>();

            services.AddScoped<ICompanyAddonsChangedWorker, CompanyAddonsChangedWorker>();
            services.AddScoped<IDeleteCompanyWorker, DeleteCompanyWorker>();
            services.AddScoped<IReviewSessionStatusChangedWorker, ReviewSessionStatusChangedWorker>();
            
            services.AddScoped<CallHistoryHubSettingsProvider>();
            services.AddScoped<IHubSynchronizationService, HubSynchronizationService>();
            services.AddScoped<HubQueries>();

            services.AddHostedService<ScopedAgentService<AgentServiceWorker2>>();
            services.AddScoped<AgentServiceWorker2>();
            // Stream-activity handler
            services.AddMessageProcessing<CompanyAddonsChangedMessage, CompanyAddonsChangedHandler>(hostContext.Configuration, "CompanyAddonsChanged");
            services.AddMessageProcessing<DeleteCompanyMessage, DeleteCompanyHandler>(hostContext.Configuration, "CompaniesDeleted");
            services.AddMessageProcessing<ReviewSessionStatusChangedMessage, ReviewSessionStatusChangedHandler>(hostContext.Configuration, "ReviewSessionStatusChanged");
        }
    }
}
