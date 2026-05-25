using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Common;
using Confirmit.Cati.Agent.Infrastructure.Settings;
using Confirmit.NetCore.Client;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.Cati.Agent.BackgroundTasks
{
    public abstract class DatabaseBackgroundTask
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DatabaseBackgroundTask> _logger;
        private readonly IBackgroundTasksSettingsProvider _backgroundTasksSettingsProvider;
        private readonly IDatabaseLockManager _lockManager;
        
        private const int MaxDelayInSec = 60;
        private static TimeSpan StopTimeout => TimeSpan.FromSeconds(30);
        
        private readonly ConcurrentDictionary<int, Task> _runningTasks = new();
        
        /// <summary>
        /// Cancellation tokens for each company-specific task that is currently running.
        /// Canceled both when process is terminated (because created as linked to GlobalCancellationToken)
        /// and when the company instance in CATI is removed.
        /// </summary>
        private readonly ConcurrentDictionary<int, CancellationTokenSource> _ctsByCompany = new();
        
        /// <summary>
        /// Global cancellation token for all tasks. Canceled when process is terminated. 
        /// </summary>
        private CancellationToken _globalCancellationToken;

        protected abstract TimeSpan SleepTimeout { get; }
        protected abstract string ResourceName { get; }
        protected abstract string Owner { get; }
        internal abstract Task DoDatabaseWork(int companyId, CancellationToken cancellationToken);
        private readonly ICompanyNameProvider _companyNameProvider;

        protected DatabaseBackgroundTask(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            _logger = serviceProvider.GetService<ILogger<DatabaseBackgroundTask>>();
            _companyNameProvider = serviceProvider.GetService<ICompanyNameProvider>();
            _backgroundTasksSettingsProvider = serviceProvider.GetService<IBackgroundTasksSettingsProvider>();
            _lockManager = serviceProvider.GetService<IDatabaseLockManager>();
        }

        /// <summary>
        /// Starts a task for the given company with the provided global cancellation token.
        /// </summary>
        public void Start(CancellationToken globalCancellationToken, int companyId = 0)
        {
            CheckSleepTimeoutIsNotZero();

            // Use TryAdd to atomically check and add, preventing race conditions
            if (!_runningTasks.TryAdd(companyId, null))
                return;
            
            var cancellationToken = CreateCancellationTokenForCompany(companyId, globalCancellationToken);

            var task = new TaskFactory().StartNew(() => TaskProcess(companyId, cancellationToken), cancellationToken).Unwrap();
            _runningTasks[companyId] = task;
        }

        /// <summary>
        /// Creates a cancellation token for the given company linked to the global cancellation token.
        /// </summary>
        private CancellationToken CreateCancellationTokenForCompany(int companyId, CancellationToken globalCancellationToken)
        {
            _globalCancellationToken = globalCancellationToken;
            
            var localTokenSource = CancellationTokenSource.CreateLinkedTokenSource(globalCancellationToken);
            
            _ctsByCompany[companyId] = localTokenSource;
            return localTokenSource.Token;
        }

        private async Task TaskProcess(int companyId, CancellationToken cancellationToken)
        {
            using (_logger.BeginScope(new Dictionary<string, object> { { "CompanyId", companyId } }))
            {
                _logger.LogInformation("{TaskIdentifier} started", GetTaskIdentifier(companyId));

                try
                {
                    // Wait a random time to avoid all threads starting at the same time
                    await InitialDelayAsync(cancellationToken);

                    while (true)
                    {
                        try
                        {
                            cancellationToken.ThrowIfCancellationRequested();

                            if (!_backgroundTasksSettingsProvider.IsCompanySuspended(companyId))
                                await DoWork(companyId, cancellationToken);
                            else
                                _logger.LogInformation("{TaskIdentifier} suspended", GetTaskIdentifier(companyId));

                            await Task.Delay(SleepTimeout, cancellationToken);
                        }
                        catch (Exception ex) when (ex is not OperationCanceledException)
                        {
                            _logger.LogError(ex, "An error occurred in iteration of '{TaskIdentifier}'. Task will continue after delay", GetTaskIdentifier(companyId));
                            
                            // Sleep before retrying to avoid tight error loops
                            await Task.Delay(SleepTimeout, cancellationToken);
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    var reason = _globalCancellationToken.IsCancellationRequested
                        ? "process shutdown"
                        : "company removal";
                    _logger.LogInformation("{TaskIdentifier} was cancelled due to {Reason}", GetTaskIdentifier(companyId), reason);
                }
            }
        }

        /// <summary>
        /// Initial randomized delay before the background loop starts. Overridable for unit tests.
        /// </summary>
        protected virtual Task InitialDelayAsync(CancellationToken cancellationToken)
        {
            return Task.Delay(TimeSpan.FromSeconds(Randomizer.Next(MaxDelayInSec)), cancellationToken);
        }

        private string GetTaskIdentifier(int companyId) => $"{GetType().Name} ({companyId})";

        private async Task DoWork(int companyId, CancellationToken cancellationToken)
        {
            using (var metrics = CatiAgentMetrics.BackgroundTaskStarted(
                       companyId,
                       GetCompanyNameLabel(companyId),
                       GetType().Name.Replace("BackgroundTask", "")))
            {
                try
                {
                    var context = _serviceProvider.GetService<IConfirmitContextAccessor>();
                    if (context != null)
                        context.ServiceProvider = _serviceProvider;

                    await _lockManager.TryExecuteWithLock(
                        companyId,
                        ResourceName,
                        Owner,
                        SleepTimeout,
                        async () => await DoDatabaseWork(companyId, cancellationToken));
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "An error occurred during the execution of '{TaskIdentifier}'", GetTaskIdentifier(companyId));
                    metrics.Fail();
                }
            }
        }

        protected async void StopAndAwaitForCompany(int companyId)
        {
            try
            {
                if (!_ctsByCompany.TryGetValue(companyId, out var cts)) 
                    return;
            
                try
                {
                    await cts.CancelAsync();

                    if (_runningTasks.TryGetValue(companyId, out var task))
                    {
                        await task.WaitAsync(StopTimeout);
                    }
                }
                finally
                {
                    cts.Dispose();
                    _ctsByCompany.TryRemove(companyId, out _);
                    _runningTasks.TryRemove(companyId, out _);
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "An error occurred while stopping '{TaskIdentifier}'", GetTaskIdentifier(companyId));
            }
        }

        /// <summary>
        /// Waits for all running tasks to finish.
        /// </summary>
        public void AwaitAllCompanies()
        {
            if (_globalCancellationToken.IsCancellationRequested)
            {
                Task.WaitAll(_runningTasks.Select(x=>x.Value).ToArray(), StopTimeout);
                _runningTasks.Clear();
            }
            else
            {
                throw new Exception("GlobalCancellationToken must be cancelled before calling AwaitAllCompanies()");
            }
        }

        private void CheckSleepTimeoutIsNotZero()
        {
            if (SleepTimeout == TimeSpan.Zero)
            {
                throw new Exception("Sleep timeout must be positive");
            }
        }

        /// <summary>
        /// Returns the number of company tasks currently running (not completed yet).
        /// Intended for testing and diagnostics.
        /// </summary>
        protected int GetRunningTasksCount()
        {
            return _runningTasks.Count(kv => kv.Value != null && !kv.Value.IsCompleted);
        }

        protected string GetCompanyNameLabel(int companyId)
        {
            var name = _companyNameProvider.Get(companyId);
            return $"{name} ({companyId})";
        }
    }
}
