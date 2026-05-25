using Confirmit.Cati.Agent.Common.Events;
using Confirmit.Cati.Agent.Domain.Services;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Confirmit.Cati.Agent.BackgroundTasks
{
    public class AlertNotificationBackgroundTask : CompanyBackgroundTask
    {
        private readonly ISupervisorNotificationService _supervisorNotificationService;
        public AlertNotificationBackgroundTask(IServiceProvider serviceProvider, ISupervisorNotificationService supervisorNotificationService) : base(serviceProvider)
        {
            _supervisorNotificationService = supervisorNotificationService;
        }

        protected override string ResourceName => "AlertNotification.Agent";

        protected override string Owner => "RunAlertNotification.Agent";

        protected override TimeSpan SleepTimeout => TimeSpan.FromSeconds(60);

        internal override async Task DoDatabaseWork(int companyId, CancellationToken cancellationToken)
        {
            var evt = new AlertNotificationThreadEvent(companyId);

            await _supervisorNotificationService.SendAlertsNotification(companyId);

            await ActivityLog.SaveAsync(evt);
        }
    }
}
