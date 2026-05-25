using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Confirmit.CatiInterviewer.Api.Services.ActivityLogging
{
    public class ActivityLogPublishService : IHostedService
    {
        private readonly IActivityLogService _activityLogService;
        private readonly ILogger<ActivityLogPublishService> _logger;
        private readonly ActivityLogSettings _settings;
        private CancellationTokenSource _cancellationTokenSource;
        private Task _publishingTask;

        public ActivityLogPublishService(
            IActivityLogService activityLogService,
            ILogger<ActivityLogPublishService> logger,
            IOptions<ActivityLogSettings> settings)
        {
            _activityLogService = activityLogService;
            _logger = logger;
            _settings = settings.Value;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            if (!_settings.Enabled)
            {
                _logger.LogInformation("Activity log publishing is disabled");
                return Task.CompletedTask;
            }

            _logger.LogInformation("Starting activity log publishing service with flush interval of {FlushInterval}",
                _settings.FlushInterval);

            _cancellationTokenSource = new CancellationTokenSource();
            _publishingTask = Task.Factory.StartNew(
                () => PublishingLoopAsync(_cancellationTokenSource.Token),
                _cancellationTokenSource.Token,
                TaskCreationOptions.LongRunning,
                TaskScheduler.Default).Unwrap();

            return Task.CompletedTask;
        }

        private async Task PublishingLoopAsync(CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    await WaitForFlushConditionAsync(cancellationToken);
                    await FlushActivityLogs(cancellationToken);
                }
            }
            catch (TaskCanceledException)
            {
                // Expected during shutdown
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error in activity log publishing loop");
            }
        }

        /// <summary>
        /// Waits until one of the flush conditions is met:
        /// 1. Threshold-based: Configured number of pending activity log entries (default: 1000)
        /// 2. Time-based: Configured flush interval has elapsed
        /// Checks the threshold at configured intervals (default: every second) to ensure responsive flushing under high load.
        /// </summary>
        private async Task WaitForFlushConditionAsync(CancellationToken cancellationToken)
        {
            var elapsed = TimeSpan.Zero;

            while (elapsed < _settings.FlushInterval && !cancellationToken.IsCancellationRequested)
            {
                if (_activityLogService.GetPendingCount() >= _settings.FlushThreshold)
                {
                    return;
                }

                await Task.Delay(_settings.CheckInterval, cancellationToken);
                elapsed += _settings.CheckInterval;
            }
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            if (!_settings.Enabled || _cancellationTokenSource == null)
            {
                return;
            }

            _logger.LogInformation("Stopping activity log publishing service");

            if (cancellationToken.IsCancellationRequested)
            {
                _logger.LogWarning("No time left for graceful shutdown of activity log service");
            }

            await _cancellationTokenSource.CancelAsync();
            await _publishingTask;

            // Final flush to ensure no data loss
            _logger.LogInformation("Performing final flush of activity logs");
            await FlushActivityLogs(CancellationToken.None);
        }

        private async Task FlushActivityLogs(CancellationToken cancellationToken)
        {
            try
            {
                await _activityLogService.FlushAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Could not flush activity logs to database");
            }
        }
    }
}
