//==== DO NOT MODIFY THIS FILE ====
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Prometheus;

namespace Confirmit.Cati.Agent;

public class MetricsService(
    ILogger<MetricsService> logger, 
    IOptions<MetricsSettings> metricsSettings)
    : BackgroundService
{
    protected override async Task ExecuteAsync(
        CancellationToken cancellationToken)
    {
        if (!metricsSettings.Value.Enabled)
        {
            logger.LogInformation("Metrics is disabled");
            return;
        }
        logger.LogInformation("MetricsService is starting...");
        cancellationToken.Register(
            () => logger.LogInformation("MetricsService is stopping..."));
        var server = new MetricServer(metricsSettings.Value.Port);
        try
        {
            server.Start();
        }
        catch (Exception e)
        {
            Console.WriteLine("Fatal error: {0}", e.Message);
            logger.LogError(e, "Failed to start MetricsService");
        }
        while (!cancellationToken.IsCancellationRequested)
        {
            await Task.Delay(
                new TimeSpan(0, 0, 30), 
                cancellationToken);
        }
        await server.StopAsync();
    }
}