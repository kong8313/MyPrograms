using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Common.Events;
using Confirmit.Cati.Agent.Domain.Services;
using Confirmit.Cati.Agent.Infrastructure.Settings;

namespace Confirmit.Cati.Agent.BackgroundTasks
{
    public class SmartHubSynchronizationBackgroundTask : CompanyBackgroundTask
    {
        private readonly IHubSynchronizationService _hubSynchronizationService;
        private readonly CallHistoryHubSettingsProvider _callHistoryHubSettingsProvider;

        public SmartHubSynchronizationBackgroundTask(
            IServiceProvider serviceProvider, IHubSynchronizationService hubSynchronizationService, CallHistoryHubSettingsProvider callHistoryHubSettingsProvider) : base(serviceProvider)
        {
            _hubSynchronizationService = hubSynchronizationService;
            _callHistoryHubSettingsProvider = callHistoryHubSettingsProvider;
        }

        protected override string ResourceName => "SmartHubSynchronization.Agent";

        protected override string Owner => "SmartHubSynchronization.Agent";

        protected override TimeSpan SleepTimeout => TimeSpan.FromMinutes(1);

        internal override async Task DoDatabaseWork(int companyId, CancellationToken cancellationToken)
        {
            if (_callHistoryHubSettingsProvider.EnableHubIntegration(companyId) && _callHistoryHubSettingsProvider.SyncEnabled(companyId))
            {
                var evt = new HubSynchronizationEvent(companyId);
            
                await _hubSynchronizationService.SynchronizeHubs(companyId);
            
                await ActivityLog.SaveAsync(evt);
            }
        }
    }
}