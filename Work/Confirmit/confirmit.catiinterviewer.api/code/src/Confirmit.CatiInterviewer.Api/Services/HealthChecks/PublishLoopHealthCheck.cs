using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Services.MessageBroker;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Confirmit.CatiInterviewer.Api.Services.HealthChecks;

public class PublishLoopHealthCheck : IHealthCheck
{
    // The publish loop runs every 200ms. A single PublishAllMessages() call can take
    // up to 60s (PublishMessageTimeout). We use 5 minutes as the threshold to avoid
    // false positives during RMQ outages while still catching genuine deadlocks.
    private static readonly TimeSpan MaxAge = TimeSpan.FromMinutes(5);

    public Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        var age = DateTimeOffset.UtcNow - PublishLoopHeartbeatTracker.LastIterationUtc;

        if (age <= MaxAge)
        {
            return Task.FromResult(HealthCheckResult.Healthy());
        }

        return Task.FromResult(HealthCheckResult.Unhealthy(
            $"Message publish loop has not completed an iteration for {age.TotalSeconds:F0}s (threshold: {MaxAge.TotalSeconds:F0}s). The loop may be deadlocked."));
    }
}
