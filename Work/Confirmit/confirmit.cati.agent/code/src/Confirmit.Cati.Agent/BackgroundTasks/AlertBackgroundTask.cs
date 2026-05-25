using Confirmit.Cati.Agent.Infrastructure.Settings;
using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Common.Events;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;

namespace Confirmit.Cati.Agent.BackgroundTasks
{
    public class AlertBackgroundTask : CompanyBackgroundTask
    {
        private readonly AlertQueries _alertQueries;

        public AlertBackgroundTask(
            IServiceProvider serviceProvider,
            AlertQueries alertQueries) : base(serviceProvider)
        {
            _alertQueries = alertQueries;
        }

        protected override string ResourceName => "AlertRecalculate.Agent";

        protected override string Owner => "BvSpAlert_RecalculateAllAdapter.Agent";

        protected override TimeSpan SleepTimeout => TimeSpan.FromSeconds(15);

        internal override async Task DoDatabaseWork(int companyId, CancellationToken cancellationToken)
        {
            var evt = new AlertThreadEvent(companyId);

            await _alertQueries.AggregateSurveyProcessDelta(companyId);
            evt.AddTiming("BvSpAggregateSurveyProcessDelta");

            await _alertQueries.BvSpSampleStatusSummaryProcessDeltaAdapter(companyId);
            evt.AddTiming("BvSpSampleStatusSummaryProcessDeltaAdapter");

            await _alertQueries.RecalculateAll(companyId);
            evt.AddTiming("BvSpAlert_RecalculateAll");

            await ActivityLog.SaveAsync(evt);
        }
    }
}
