using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Common.Events;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.Cati.Agent.Infrastructure.Settings;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;

namespace Confirmit.Cati.Agent.BackgroundTasks
{
    public class AppointmentAlertBackgroundTask : CompanyBackgroundTask
    {
        private readonly ITimezoneService _timezoneService;
        private readonly AlertQueries _alertQueries;
        private readonly AppointmentAlertSettingsProvider _appointmentAlertSettingsProvider;

        public AppointmentAlertBackgroundTask(
            IServiceProvider serviceProvider,
            ITimezoneService timezoneService,
            AlertQueries alertQueries,
            AppointmentAlertSettingsProvider appointmentAlertSettingsProvider) : base(serviceProvider)
        {
            _timezoneService = timezoneService;
            _alertQueries = alertQueries;
            _appointmentAlertSettingsProvider = appointmentAlertSettingsProvider;
        }

        protected override string ResourceName => "AppointmentAlertRecalculate.Agent";

        protected override string Owner => "BvSpAlert_RecalculateAppointmentAdapter.Agent";

        protected override TimeSpan SleepTimeout => TimeSpan.FromSeconds(60);

        internal override async Task DoDatabaseWork(int companyId, CancellationToken cancellationToken)
        {
            var evt = new AppointmentAlertThreadEvent(companyId);

            await _alertQueries.RecalculateAppointment(
                 companyId,
                 _appointmentAlertSettingsProvider.ShortInterval(companyId),
                 _appointmentAlertSettingsProvider.LongInterval(companyId),
                 await _timezoneService.GetDefaultCallCenterTimezoneId(companyId));

            await ActivityLog.SaveAsync(evt);
        }
    }
}
