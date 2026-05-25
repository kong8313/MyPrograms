using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;

namespace Confirmit.Cati.Agent.BackgroundTasks
{
    public class BackgroundTasksManager
    {
        private readonly IEnumerable<DatabaseBackgroundTask> _masterTasks;
        private readonly IEnumerable<CompanyBackgroundTask> _companyTasks;
        private readonly BackgroundTaskManagerBackgroundTask _backgroundTaskManagerBackgroundTask;
        
        public BackgroundTasksManager(
            AggregateInterviewerPerformanceBackgroundTask aggregateInterviewerPerformanceBackgroundTask,
            QuotaBalancingBackgroundTask quotaBalancingBackgroundTask,
            CompanySynchronizationBackgroundTask companySynchronizationBackgroundTask,
            AlertBackgroundTask alertBackgroundTask,
            AppointmentAlertBackgroundTask appointmentAlertBackgroundTask,
            AlertNotificationBackgroundTask alertNotificationBackgroundTask,
            MetricsLoggerBackgroundTask metricsLoggerBackgroundTask,
            BackgroundTaskManagerBackgroundTask backgroundTaskManagerBackgroundTask,
            SmartHubSynchronizationBackgroundTask smartHubSynchronizationBackgroundTask,
            IOptions<MetricsSettings> metricsSettings)
        {
            _masterTasks = new List<DatabaseBackgroundTask>
            {
                companySynchronizationBackgroundTask
            };

            var companyTasks = new List<CompanyBackgroundTask>
            {
                aggregateInterviewerPerformanceBackgroundTask,
                quotaBalancingBackgroundTask,
                alertBackgroundTask,
                appointmentAlertBackgroundTask,
                alertNotificationBackgroundTask,
                smartHubSynchronizationBackgroundTask
            };
            
            if (metricsSettings.Value.Enabled)
            {
                companyTasks.Add(metricsLoggerBackgroundTask);
            }

            _companyTasks = companyTasks;
            _backgroundTaskManagerBackgroundTask = backgroundTaskManagerBackgroundTask;
        }

        public async Task StartBackgroundTasks(CancellationToken cancellationToken)
        {
            foreach (var task in _masterTasks)
            {
                task.Start(cancellationToken);
            }

            foreach (var task in _companyTasks)
            {
                await task.StartForAllCompanies(cancellationToken);
            }

            _backgroundTaskManagerBackgroundTask.Start(cancellationToken);
        }

        public void AwaitBackgroundTasks()
        {
            foreach (var task in _masterTasks.Union(_companyTasks))
            {
                task.AwaitAllCompanies();
            }
        } 
    }
}
