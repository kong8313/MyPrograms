using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Common.Events;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Confirmit.Cati.Agent.Infrastructure.Settings;

namespace Confirmit.Cati.Agent.BackgroundTasks
{
    public class AggregateInterviewerPerformanceBackgroundTask : CompanyBackgroundTask
    {
        private const string CompletedItses = "13"; //For now only calls with its=13 is considered as completed.

        private readonly ITimezoneService _timezoneService;
        private readonly InterviewerPerformanceQueries _interviewerPerformanceQueries;

        public AggregateInterviewerPerformanceBackgroundTask(
            IServiceProvider serviceProvider,
            ITimezoneService timezoneService,
            InterviewerPerformanceQueries interviewerPerformanceQueries) : base(serviceProvider)
        {
            _timezoneService = timezoneService;
            _interviewerPerformanceQueries = interviewerPerformanceQueries;
        }

        protected override TimeSpan SleepTimeout => TimeSpan.FromMinutes(3);

        protected override string ResourceName => "AggregateInterviewerPerformance.Agent";

        protected override string Owner => "BvSpAggregateInterviewerPerformanceAdapter.Agent";

        internal override async Task DoDatabaseWork(int companyId, CancellationToken cancellationToken)
        {
            var evt = new AggregateInterviewerPerformanceThreadEvent(companyId);

            var defaultTimezoneId = await _timezoneService.GetDefaultCallCenterTimezoneId(companyId);
            var callCenterLocalTime = (await _timezoneService.ConvertTimeFromUtc(companyId, defaultTimezoneId, DateTime.UtcNow)).Date;
            var startDate = await _timezoneService.ConvertTimeToUtc(companyId, defaultTimezoneId, callCenterLocalTime);

            await _interviewerPerformanceQueries.Aggregate(companyId, startDate, CompletedItses);

            await ActivityLog.SaveAsync(evt);
        }
    }
}
