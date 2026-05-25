//==== DO NOT MODIFY THIS FILE ====
using System;
using System.Threading;
using Confirmit.NetCore.Client;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace Confirmit.Cati.Agent;

internal class ScopedAgentService<T>(
    ILogger<ScopedAgentService<T>> logger,
    IHostApplicationLifetime applicationLifetime,
    IServiceProvider services)
    : BackgroundServiceX
    where T : IScopedAgentServiceWorker
{
    protected override async System.Threading.Tasks.Task ExecuteAsync(
        CancellationToken cancellationToken)
    {
        logger.LogInformation("Starting {ScopedService}...", typeof(T).Name);
        cancellationToken.Register(
            () => logger.LogInformation("Stopping {ScopedService}...", typeof(T).Name));
        try
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetService<IConfirmitContextAccessor>();
            if (context != null)
                context.ServiceProvider = scope.ServiceProvider;
            var worker = scope.ServiceProvider.GetRequiredService<T>();
            await worker.ExecuteTaskAsync(cancellationToken);
            logger.LogInformation("Completed {ScopedService}", typeof(T).Name);
            applicationLifetime.StopApplication();
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception e)
        {
            logger.LogCritical(e, "{message}", e.Message);
            applicationLifetime.StopApplication();
            throw;
        }
    }
}