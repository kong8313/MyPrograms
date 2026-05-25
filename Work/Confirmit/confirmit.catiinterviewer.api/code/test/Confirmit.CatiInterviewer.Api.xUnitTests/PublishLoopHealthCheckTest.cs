using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Services.HealthChecks;
using Confirmit.CatiInterviewer.Api.Services.MessageBroker;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests
{
    public class PublishLoopHealthCheckTest
    {
        private readonly PublishLoopHealthCheck _healthCheck = new();

        [Fact]
        public async Task ReturnsHealthy_WhenLastIterationIsRecent()
        {
            PublishLoopHeartbeatTracker.MarkLoopIterationCompleted();

            var result = await _healthCheck.CheckHealthAsync(new HealthCheckContext(), CancellationToken.None);

            Assert.Equal(HealthStatus.Healthy, result.Status);
        }

        [Fact]
        public async Task ReturnsUnhealthy_WhenLastIterationExceedsThreshold()
        {
            // Force the tracker to a timestamp older than 5 minutes.
            PublishLoopHeartbeatTracker.MarkLoopIterationCompleted();
            // We cannot directly set the timestamp, so we rely on the static state.
            // Instead, use reflection to set LastIterationUtc to a stale value.
            var prop = typeof(PublishLoopHeartbeatTracker).GetProperty(nameof(PublishLoopHeartbeatTracker.LastIterationUtc));
            prop!.SetValue(null, DateTimeOffset.UtcNow.AddMinutes(-6));

            var result = await _healthCheck.CheckHealthAsync(new HealthCheckContext(), CancellationToken.None);

            Assert.Equal(HealthStatus.Unhealthy, result.Status);
            Assert.Contains("deadlocked", result.Description);

            // Restore healthy state for other tests.
            PublishLoopHeartbeatTracker.MarkLoopIterationCompleted();
        }

        [Fact]
        public void MarkLoopIterationCompleted_UpdatesTimestamp()
        {
            var before = DateTimeOffset.UtcNow;
            PublishLoopHeartbeatTracker.MarkLoopIterationCompleted();
            var after = DateTimeOffset.UtcNow;

            Assert.InRange(PublishLoopHeartbeatTracker.LastIterationUtc, before, after);
        }
    }
}
