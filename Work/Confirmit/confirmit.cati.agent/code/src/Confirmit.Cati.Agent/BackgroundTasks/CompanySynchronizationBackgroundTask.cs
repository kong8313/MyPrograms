using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Services;
using Microsoft.Extensions.Logging;

namespace Confirmit.Cati.Agent.BackgroundTasks
{
    public class CompanySynchronizationBackgroundTask : DatabaseBackgroundTask
    {
        private readonly ICompanySynchronizationService _companySynchronizationService;
        private readonly ILogger<CompanySynchronizationBackgroundTask> _logger;

        public CompanySynchronizationBackgroundTask(
            ICompanySynchronizationService companySynchronizationService,
            IServiceProvider serviceProvider,
            ILogger<CompanySynchronizationBackgroundTask> logger)
            : base(serviceProvider)
        {
            _companySynchronizationService = companySynchronizationService;
            _logger = logger;
        }

        protected override TimeSpan SleepTimeout => TimeSpan.FromHours(1);

        protected override string ResourceName => "CompanySynchronizationThread.Agent";

        protected override string Owner => "RunSynchronization.Agent";

        internal override async Task DoDatabaseWork(int companyId, CancellationToken cancellationToken)
        {
            try
            {
                await _companySynchronizationService.SynchronizeAllCompanies(cancellationToken);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, $"The first attempt to synchronize all companies has failed. Waiting 5 minutes before trying again.");
                await Task.Delay(TimeSpan.FromMinutes(5), cancellationToken);

                await _companySynchronizationService.SynchronizeAllCompanies(cancellationToken);
            }
        }
    }
}
