using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.BackgroundTasks;
using Confirmit.Cati.Agent.Domain.Services;
using Microsoft.Extensions.Logging;

namespace Confirmit.Cati.Agent;

internal class AgentServiceWorker2(
    ILogger<AgentServiceWorker2> logger,
    ICatiAvailabilityChecker catiAvailabilityChecker,
    BackgroundTasksManager backgroundTasksManager)
    : IScopedAgentServiceWorker
{
    public async Task ExecuteTaskAsync(CancellationToken cancellationToken)
    {
        try
        {
            logger.LogInformation("Starting AgentServiceWorker...");

            cancellationToken.ThrowIfCancellationRequested();
            logger.LogInformation("Check if CATI is available on the system. CatiSqlServerName and MultimodeBaseURL in configuration table must have value. ");
            while (!catiAvailabilityChecker.IsAvailable())
            {
                await Task.Delay(TimeSpan.FromMinutes(5), cancellationToken);
            }

            await backgroundTasksManager.StartBackgroundTasks(cancellationToken);

            await Task.Delay(-1, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            // Allow cancellation token to propagate cancellation to linked tokens created in
            // DatabaseBackgroundTask.CreateCancellationTokenForCompany method
            await Task.Yield();
            
            backgroundTasksManager.AwaitBackgroundTasks();
            throw;
        }
        catch (Exception e)
        {
            try
            {
                logger.LogError(e, e.Message);
            }
            catch
            {
                /* ignored */
            }
        }
    }
}
