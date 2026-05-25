using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.Cati.Agent.BackgroundTasks
{
    public class MetricsLoggerBackgroundTask : CompanyBackgroundTask
    {
        private readonly MetricQueries _metricQueries;

        public MetricsLoggerBackgroundTask(
            IServiceProvider serviceProvider,
            MetricQueries metricQueries) : base(serviceProvider)
        {
            _metricQueries = metricQueries;
        }

        protected override string ResourceName => "MetricsLogger.Agent";

        protected override string Owner => "MetricsLogger.Agent";

        protected override TimeSpan SleepTimeout => TimeSpan.FromMinutes(1);

        internal override async Task DoDatabaseWork(int companyId, CancellationToken cancellationToken)
        {
            await DoAsyncOperations(companyId);
            
            await DoInterviewers(companyId);
            
            await DoSupervisors(companyId);
        }

        private async Task DoAsyncOperations(int companyId)
        {
            var counts = await _metricQueries.GetAsyncOperationsCount(companyId,
                (int)Math.Round(SleepTimeout.TotalSeconds, 0));

            var finalCounts = (
                from asyncOperationType in Enum.GetValues<AsyncOperationType>()
                from state in new []{AsyncOperationState.Queued, AsyncOperationState.Executing, AsyncOperationState.Completed}
                select new MetricQueries.AsyncOperationCounts
                {
                    State = state,
                    OperationType = asyncOperationType,
                    Count = counts
                        .Where(x => x.OperationType == asyncOperationType && x.State == state)
                        .Sum(y => y.Count)
                }).ToList();

            var queued = finalCounts.Where(x => x.State == AsyncOperationState.Queued).ToList();

            foreach (var queuedCounts in queued)
            {
                CatiAgentMetrics.QueuedAsyncOperationsCount
                    .WithLabels(companyId.ToString(), GetCompanyNameLabel(companyId), queuedCounts.OperationType.ToString())
                    .Set(queuedCounts.Count);
            }

            var inProgress = finalCounts.Where(x => x.State == AsyncOperationState.Executing).ToList();
            foreach (var inProgressCounts in inProgress)
            {
                CatiAgentMetrics.ExecutingAsyncOperationsCount
                    .WithLabels(companyId.ToString(), GetCompanyNameLabel(companyId), inProgressCounts.OperationType.ToString())
                    .Set(inProgressCounts.Count);
            }

            var finished = finalCounts
                .Where(x => x.State == AsyncOperationState.Completed).ToList();

            foreach (var finishedCounts in finished)
            {
                CatiAgentMetrics.FinishedAsyncOperationsCount
                    .WithLabels(companyId.ToString(), GetCompanyNameLabel(companyId), finishedCounts.OperationType.ToString(),
                        finishedCounts.State.ToString())
                    .Inc(finishedCounts.Count);
            }
        }

        private async Task DoInterviewers(int companyId)
        {
            var stats = await _metricQueries.GetLoggedInInterviewersCount(companyId);

            CatiAgentMetrics.LoggedInInterviewersCount
                .WithLabels(companyId.ToString(), GetCompanyNameLabel(companyId), AgentType.LiveAgent.ToString())
                .Set(stats.Live);

            CatiAgentMetrics.LoggedInInterviewersCount
                .WithLabels(companyId.ToString(), GetCompanyNameLabel(companyId), AgentType.IvrAgent.ToString())
                .Set(stats.Ivr);
        }
        
        private async Task DoSupervisors(int companyId)
        {
            var stats = await _metricQueries.GetLoggedInSupervisorsCount(companyId);

            CatiAgentMetrics.LoggedInSupervisorsCount
                .WithLabels(companyId.ToString(), GetCompanyNameLabel(companyId))
                .Set(stats);
        }
    }
}
