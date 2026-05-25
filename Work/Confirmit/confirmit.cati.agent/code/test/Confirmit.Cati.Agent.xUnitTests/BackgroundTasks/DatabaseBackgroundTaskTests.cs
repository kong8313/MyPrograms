using System;
using System.Threading;
using System.Diagnostics;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.BackgroundTasks;
using Confirmit.Cati.Agent.xUnitTests.Stubs;
using Confirmit.Cati.Agent.Infrastructure.Settings;
using Confirmit.NetCore.Cati.Framework.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Confirmit.Cati.Agent.xUnitTests.BackgroundTasks
{
    public class DatabaseBackgroundTaskTests
    {
        private const int CompanyId = 123;

        private (ServiceProvider sp,
                 TestLogger<DatabaseBackgroundTask> logger,
                 FakeDatabaseLockManager lockManager,
                 StubBackgroundTasksSettingsProvider settings)
            BuildServices(Func<int, bool> isSuspended = null, bool acquireLock = true)
        {
            var services = new ServiceCollection();

            var logger = new TestLogger<DatabaseBackgroundTask>();
            var lockManager = new FakeDatabaseLockManager { ShouldAcquireLock = acquireLock };
            var settings = new StubBackgroundTasksSettingsProvider
            {
                IsSuspendedFunc = isSuspended ?? (_ => false)
            };

            services.AddSingleton<ILogger<DatabaseBackgroundTask>>(logger);
            services.AddSingleton<IDatabaseLockManager>(lockManager);
            services.AddSingleton<IBackgroundTasksSettingsProvider>(settings);
            services.AddSingleton<ICompanyNameProvider>(new StubCompanyNameProvider());

            return (services.BuildServiceProvider(), logger, lockManager, settings);
        }

        [Fact]
        public async Task OperationCanceledInsideWork_LogsCompanyRemoval()
        {
            var (sp, logger, _, _) = BuildServices();
            var task = new SimpleTestBackgroundTask(sp)
            {
                CancelOnIteration = 1,
                OverrideSleepTimeout = TimeSpan.FromMilliseconds(5)
            };

            using var cts = new CancellationTokenSource();
            await task.StartAsync(cts.Token, CompanyId);
            await task.WaitForCompletionAsync(TimeSpan.FromSeconds(2));

            Assert.True(logger.Contains(LogLevel.Information, "was cancelled due to company removal"));
        }

        [Fact]
        public async Task MultipleConsecutiveExceptions_TaskContinues_AndLogsEach()
        {
            var (sp, logger, _, _) = BuildServices();
            var task = new SimpleTestBackgroundTask(sp)
            {
                ThrowForFirstNIterations = 3,
                MaxIterations = 5,
                OverrideSleepTimeout = TimeSpan.FromMilliseconds(10)
            };

            using var cts = new CancellationTokenSource();
            await task.StartAsync(cts.Token, CompanyId);
            await task.WaitForCompletionAsync(TimeSpan.FromSeconds(3));

            Assert.Equal(5, task.IterationCount);
            Assert.True(logger.Count(LogLevel.Error, "An error occurred during the execution") >= 3);
        }

        [Fact]
        public async Task DuplicateStart_Ignored_PerCompany()
        {
            var (sp, _, _, _) = BuildServices();
            var task = new SimpleTestBackgroundTask(sp) { OverrideSleepTimeout = TimeSpan.FromMilliseconds(5) };

            using var cts = new CancellationTokenSource();
            await task.StartAsync(cts.Token, CompanyId);
            await task.StartAsync(cts.Token, CompanyId); // duplicate

            // Let it start and stabilize
            await Task.Delay(50);

            // There should be exactly one running task for the company
            Assert.Equal(1, task.GetRunningTasksCount());

            cts.Cancel();
            await task.WaitForCompletionAsync(TimeSpan.FromSeconds(2));
        }

        [Fact]
        public async Task SleepTimeoutEnforced_AfterException()
        {
            var (sp, _, _, _) = BuildServices();
            var sleep = TimeSpan.FromMilliseconds(80);
            var task = new SimpleTestBackgroundTask(sp)
            {
                ThrowForFirstNIterations = 2,
                MaxIterations = 3,
                OverrideSleepTimeout = sleep
            };

            using var cts = new CancellationTokenSource();
            var sw = Stopwatch.StartNew();
            await task.StartAsync(cts.Token, CompanyId);
            await task.WaitForCompletionAsync(TimeSpan.FromSeconds(3));
            sw.Stop();

            Assert.True(sw.Elapsed >= sleep + sleep, $"Elapsed {sw.Elapsed} should be >= {sleep * 2}");
        }

        [Fact]
        public async Task StopAndAwaitForCompany_StopsOnlyThatCompany()
        {
            var (sp, logger, _, _) = BuildServices();
            var task = new SimpleTestBackgroundTask(sp) { OverrideSleepTimeout = TimeSpan.FromMilliseconds(5) };

            using var cts = new CancellationTokenSource();
            await task.StartAsync(cts.Token, CompanyId);

            // Stop company and wait a bit for async void to complete
            var waitHandle = task.WaitForCompletionAsync(TimeSpan.FromSeconds(2));
            task.StopCompany(CompanyId);
            await waitHandle;

            Assert.Equal(0, task.GetRunningTasksCount());
            Assert.True(logger.Contains(LogLevel.Information, "was cancelled due to company removal"));

            cts.Cancel();
        }

        [Fact]
        public async Task LogsContainTaskIdentifierWithCompanyId_OnStart()
        {
            var (sp, logger, _, _) = BuildServices();
            var task = new SimpleTestBackgroundTask(sp) { MaxIterations = 1, OverrideSleepTimeout = TimeSpan.FromMilliseconds(5) };

            using var cts = new CancellationTokenSource();
            await task.StartAsync(cts.Token, CompanyId);
            await task.WaitForCompletionAsync(TimeSpan.FromSeconds(2));

            Assert.True(logger.Contains(LogLevel.Information, $"{nameof(SimpleTestBackgroundTask)} ({CompanyId}) started"));
        }

        [Fact]
        public void SleepTimeoutZero_ThrowsOnStart()
        {
            var (sp, _, _, _) = BuildServices();
            var task = new SimpleTestBackgroundTask(sp) { OverrideSleepTimeout = TimeSpan.Zero };

            using var cts = new CancellationTokenSource();
            Assert.Throws<Exception>(() => task.Start(cts.Token, CompanyId));
        }

        [Fact]
        public async Task LongRunningWork_Cancellation_NoErrorsLogged()
        {
            var (sp, logger, _, _) = BuildServices();
            var task = new SimpleTestBackgroundTask(sp)
            {
                WorkDelay = TimeSpan.FromMilliseconds(150),
                OverrideSleepTimeout = TimeSpan.FromMilliseconds(10)
            };

            using var cts = new CancellationTokenSource();
            await task.StartAsync(cts.Token, CompanyId);

            // Allow it to enter work, then cancel
            await Task.Delay(50);
            cts.Cancel();
            await task.WaitForCompletionAsync(TimeSpan.FromSeconds(2));

            Assert.Equal(0, logger.Count(LogLevel.Error, ""));
        }

        [Fact]
        public async Task SuspendedCompany_DoesNotCallLockManager()
        {
            var (sp, logger, lockManager, settings) = BuildServices(isSuspended: _ => true);
            var task = new SimpleTestBackgroundTask(sp) { OverrideSleepTimeout = TimeSpan.FromMilliseconds(5) };

            using var cts = new CancellationTokenSource();
            await task.StartAsync(cts.Token, CompanyId);
            await Task.Delay(60);
            cts.Cancel();
            await task.WaitForCompletionAsync(TimeSpan.FromSeconds(2));

            Assert.Equal(0, task.IterationCount);
            Assert.Equal(0, lockManager.AcquireInvocationCount);
            Assert.True(logger.Contains(LogLevel.Information, "suspended"));
        }

        [Fact]
        public async Task ContinuesAfterException_DoDatabaseWorkThrows_TaskKeepsRunning()
        {
            var (sp, logger, _, _) = BuildServices();
            var task = new SimpleTestBackgroundTask(sp)
            {
                MaxIterations = 5,
                ThrowOnIteration = 2,
                OverrideSleepTimeout = TimeSpan.FromMilliseconds(5)
            };

            using var cts = new CancellationTokenSource();
            await task.StartAsync(cts.Token, CompanyId);
            await task.WaitForCompletionAsync(TimeSpan.FromSeconds(2));

            Assert.Equal(5, task.IterationCount);
            Assert.True(logger.Contains(LogLevel.Error, "An error occurred during the execution"));
        }

        [Fact]
        public async Task GlobalCancellation_LogsProcessShutdown()
        {
            var (sp, logger, _, _) = BuildServices();
            var task = new SimpleTestBackgroundTask(sp)
            {
                OverrideSleepTimeout = TimeSpan.FromMilliseconds(5)
            };

            using var cts = new CancellationTokenSource();
            await task.StartAsync(cts.Token, CompanyId);

            // Wait until first iteration finished then cancel globally
            var start = DateTime.UtcNow;
            while (task.IterationCount < 1 && DateTime.UtcNow - start < TimeSpan.FromSeconds(1))
                await Task.Delay(5);

            cts.Cancel();
            await task.WaitForCompletionAsync(TimeSpan.FromSeconds(2));

            Assert.True(logger.Contains(LogLevel.Information, "was cancelled due to process shutdown"));
        }

        [Fact]
        public async Task SuspendedCompany_SkipsWorkButLogsSuspended()
        {
            var (sp, logger, _, _) = BuildServices(isSuspended: _ => true);
            var task = new SimpleTestBackgroundTask(sp)
            {
                OverrideSleepTimeout = TimeSpan.FromMilliseconds(5)
            };

            using var cts = new CancellationTokenSource();
            await task.StartAsync(cts.Token, CompanyId);

            await Task.Delay(50);
            cts.Cancel();
            await task.WaitForCompletionAsync(TimeSpan.FromSeconds(2));

            Assert.Equal(0, task.IterationCount);
            Assert.True(logger.Contains(LogLevel.Information, "suspended"));
        }

        [Fact]
        public async Task LockNotAcquired_TaskStillLoops_NoWorkExecuted()
        {
            var (sp, logger, lockManager, _) = BuildServices(acquireLock: false);
            var task = new SimpleTestBackgroundTask(sp)
            {
                OverrideSleepTimeout = TimeSpan.FromMilliseconds(5)
            };

            using var cts = new CancellationTokenSource();
            await task.StartAsync(cts.Token, CompanyId);

            await Task.Delay(50);
            cts.Cancel();
            await task.WaitForCompletionAsync(TimeSpan.FromSeconds(2));

            Assert.True(lockManager.AcquireInvocationCount > 0);
            Assert.Equal(0, task.IterationCount);
        }

        [Fact]
        public async Task TwoCompanies_StopOne_OtherKeepsRunning()
        {
            var (sp, _, _, _) = BuildServices();
            var task = new SimpleTestBackgroundTask(sp) { OverrideSleepTimeout = TimeSpan.FromMilliseconds(5) };

            using var cts = new CancellationTokenSource();
            await task.StartAsync(cts.Token, 1);
            await task.StartAsync(cts.Token, 2);

            // Let both iterate
            await Task.Delay(60);

            // Stop company 1
            task.StopCompany(1);

            // Allow for stop and another iteration on company 2
            await Task.Delay(100);

            // Company 1 should be stopped, but there should still be 1 running (company 2)
            Assert.True(task.GetIterationCountFor(1) > 0);
            Assert.True(task.GetIterationCountFor(2) > 0);
            Assert.Equal(1, task.GetRunningTasksCount());

            cts.Cancel();
            await task.WaitForCompletionAsync(TimeSpan.FromSeconds(2));
        }

        [Fact]
        public async Task TwoCompanies_ExceptionStormInOne_DoesNotAffectOther()
        {
            var (sp, logger, _, _) = BuildServices();
            var task = new SimpleTestBackgroundTask(sp) { OverrideSleepTimeout = TimeSpan.FromMilliseconds(5) };
            task.ThrowForFirstNIterationsByCompany[1] = 3;

            using var cts = new CancellationTokenSource();
            await task.StartAsync(cts.Token, 1);
            await task.StartAsync(cts.Token, 2);

            await Task.Delay(150);
            cts.Cancel();
            await task.WaitForCompletionAsync(TimeSpan.FromSeconds(2));

            Assert.True(logger.Count(LogLevel.Error, "An error occurred during the execution") >= 1);
            Assert.True(task.GetIterationCountFor(2) > 0);
        }

        [Fact]
        public async Task TwoCompanies_LockFailureIsolatedToOne()
        {
            var (sp, _, lockManager, _) = BuildServices();
            lockManager.ShouldAcquireLockByCompany = id => id == 2; // company 1 always fails

            var task = new SimpleTestBackgroundTask(sp) { OverrideSleepTimeout = TimeSpan.FromMilliseconds(5) };

            using var cts = new CancellationTokenSource();
            await task.StartAsync(cts.Token, 1);
            await task.StartAsync(cts.Token, 2);

            await Task.Delay(100);
            cts.Cancel();
            await task.WaitForCompletionAsync(TimeSpan.FromSeconds(2));

            // Company 1 should not execute work, company 2 should
            Assert.Equal(0, task.GetIterationCountFor(1));
            Assert.True(task.GetIterationCountFor(2) > 0);
        }

        [Fact]
        public async Task TwoCompanies_PerCompanyLongRunningOverlap()
        {
            var (sp, _, _, _) = BuildServices();
            var task = new SimpleTestBackgroundTask(sp) { OverrideSleepTimeout = TimeSpan.FromMilliseconds(5) };
            task.WorkDelayByCompany[1] = TimeSpan.FromMilliseconds(150);

            using var cts = new CancellationTokenSource();
            await task.StartAsync(cts.Token, 1);
            await task.StartAsync(cts.Token, 2);

            // While company 1 is in long-running work, company 2 should still iterate
            await Task.Delay(80);

            var iter2During = task.GetIterationCountFor(2);
            Assert.True(iter2During > 0);

            cts.Cancel();
            await task.WaitForCompletionAsync(TimeSpan.FromSeconds(2));
        }

        [Fact]
        public async Task TwoCompanies_AwaitAllCompanies_AfterGlobalCancel()
        {
            var (sp, _, _, _) = BuildServices();
            var task = new SimpleTestBackgroundTask(sp) { OverrideSleepTimeout = TimeSpan.FromMilliseconds(5) };

            using var cts = new CancellationTokenSource();
            task.Start(cts.Token, 1);
            task.Start(cts.Token, 2);

            await Task.Delay(60);
            cts.Cancel();

            // Should not throw when global is cancelled
            task.AwaitAllCompanies();

            Assert.Equal(0, task.GetRunningTasksCount());
        }
    }
}
