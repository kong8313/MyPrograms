using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Microsoft.Extensions.Logging;

namespace Confirmit.Cati.Agent.BackgroundTasks
{
    public class BackgroundTaskManagerBackgroundTask(
        CompanyEvents companyEvents,
        ICompanyQueries companyQueries,
        ILogger<BackgroundTaskManagerBackgroundTask> logger)
    {
        private TimeSpan SleepTimeout => TimeSpan.FromHours(1);

        public void Start(CancellationToken cancellationToken)
        {
            new TaskFactory().StartNew(() => TaskProcess(cancellationToken), cancellationToken).Unwrap();
        
        }
        
        private async Task TaskProcess(CancellationToken cancellationToken)
        {
            logger.LogInformation("Start manager of background tasks");
            
            var savedCompanyIds = await companyQueries.GetCatiInstanceIds();
            
            while (true)
            {
                await Task.Delay(SleepTimeout, cancellationToken);
                
                cancellationToken.ThrowIfCancellationRequested();
                try
                {
                    var newCompanyIds = await companyQueries.GetCatiInstanceIds();
                    
                    var companyIdsToAdd = newCompanyIds.Except(savedCompanyIds);
                    var companyIdsToRemove = savedCompanyIds.Except(newCompanyIds);
                    
                    foreach (var companyId in companyIdsToAdd)
                    {
                        logger.LogInformation($"Run background tasks for company with id {companyId}");
                        companyEvents.OnCompanyAdded(companyId);
                    }
                    
                    foreach (var companyId in companyIdsToRemove)
                    {
                        logger.LogInformation($"Stop background tasks for company with id {companyId}");
                        companyEvents.OnCompanyRemoved(companyId);
                    }
                    
                    savedCompanyIds = newCompanyIds;
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, $"BackgroundTaskManagerBackgroundTask fell down with the error: {ex.Message}");
                }
            }
        }
    }
}
