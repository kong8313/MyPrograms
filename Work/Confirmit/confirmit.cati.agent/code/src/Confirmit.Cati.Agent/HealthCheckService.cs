//==== DO NOT MODIFY THIS FILE ====
using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.NetCore.ApplicationHealth;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Confirmit.Cati.Agent;

public class HealthCheckService(
    ILogger<HealthCheckService> logger,
    IOptions<ApplicationHealthSettings> applicationHealthSettings,
    IHostApplicationLifetime applicationLifetime,
    IApplicationHealth applicationHealth)
    : BackgroundService
{
    protected override async Task ExecuteAsync(
        CancellationToken cancellationToken)
    {
        logger.LogInformation("HealthCheckService is starting...");
        cancellationToken.Register(
            () => logger.LogInformation("HealthCheckService is stopping..."));
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                applicationHealth.HealthCheck();
            }
            catch (Exception e)
            {
                logger.LogCritical(e, "{message}", e.Message);
                applicationLifetime.StopApplication();
                throw;
            }
            await Task.Delay(
                new TimeSpan(0, 0, applicationHealthSettings.Value.HealthCheckInterval), 
                cancellationToken);
        }
    }
}