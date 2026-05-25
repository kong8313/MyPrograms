using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.BackgroundTasks;

namespace Confirmit.Cati.Agent.xUnitTests.Stubs
{
    /// <summary>
    /// Testable implementation of DatabaseBackgroundTask exposing internal state for assertions.
    /// </summary>
    internal class SimpleTestBackgroundTask : DatabaseBackgroundTask
    {
        private int _iterationCount;
        private readonly ConcurrentDictionary<int, int> _iterationsByCompany = new();
        private readonly object _gate = new();

        public int IterationCount
        {
            get
            {
                lock (_gate)
                {
                    return _iterationCount;
                }
            }
        }

        protected override Task InitialDelayAsync(CancellationToken cancellationToken)
        {
            // Skip randomized startup delay in tests for determinism/speed
            return Task.CompletedTask;
        }

        public int? ThrowOnIteration { get; set; }
        public int ThrowForFirstNIterations { get; set; }
        public int? CancelOnIteration { get; set; }
        public Dictionary<int, int> ThrowForFirstNIterationsByCompany { get; } = new();

        public Exception ExceptionToThrow { get; set; } = new InvalidOperationException("Test failure");
        public int? MaxIterations { get; set; }
        public Action<int> IterationCallback { get; set; }
        public TimeSpan? WorkDelay { get; set; }
        public Dictionary<int, TimeSpan> WorkDelayByCompany { get; } = new();

        public TimeSpan OverrideSleepTimeout { get; set; } = TimeSpan.FromMilliseconds(10);
        public string OverrideResourceName { get; set; } = "TestResource";
        public string OverrideOwner { get; set; } = "TestOwner";

        private CancellationTokenSource _cts;

        public SimpleTestBackgroundTask(IServiceProvider serviceProvider)
            : base(serviceProvider)
        {
        }

        protected override TimeSpan SleepTimeout => OverrideSleepTimeout;
        protected override string ResourceName => OverrideResourceName;
        protected override string Owner => OverrideOwner;

        internal override async Task DoDatabaseWork(int companyId, CancellationToken cancellationToken)
        {
            if (WorkDelayByCompany.TryGetValue(companyId, out var perCompanyDelay))
                await Task.Delay(perCompanyDelay, cancellationToken);
            else if (WorkDelay.HasValue)
                await Task.Delay(WorkDelay.Value, cancellationToken);

            int iteration;
            lock (_gate)
            {
                iteration = ++_iterationCount;
            }

            var companyIteration = _iterationsByCompany.AddOrUpdate(companyId, 1, (_, v) => v + 1);

            IterationCallback?.Invoke(iteration);

            if (CancelOnIteration.HasValue && iteration == CancelOnIteration.Value)
                throw new OperationCanceledException(cancellationToken);

            if (ThrowForFirstNIterationsByCompany.TryGetValue(companyId, out var nPerCompany) && companyIteration <= nPerCompany)
                throw ExceptionToThrow;

            if (ThrowForFirstNIterations > 0 && iteration <= ThrowForFirstNIterations)
                throw ExceptionToThrow;

            if (ThrowOnIteration.HasValue && iteration == ThrowOnIteration.Value)
                throw ExceptionToThrow;

            if (MaxIterations.HasValue && iteration >= MaxIterations.Value)
                _cts?.Cancel();

            await Task.CompletedTask;
        }

        public Task StartAsync(CancellationToken token, int companyId = 0)
        {
            _cts = CancellationTokenSource.CreateLinkedTokenSource(token);
            Start(_cts.Token, companyId);
            return Task.CompletedTask;
        }

        public async Task WaitForCompletionAsync(TimeSpan timeout)
        {
            if (_cts == null)
                throw new InvalidOperationException("Task was not started.");

            var start = DateTime.UtcNow;
            while (!_cts.IsCancellationRequested && GetRunningTasksCount() > 0)
            {
                if (DateTime.UtcNow - start > timeout)
                {
                    _cts.Cancel();
                    throw new TimeoutException("Test background task did not finish in time.");
                }

                await Task.Delay(5);
            }

            // Small grace period to allow TaskProcess to reach its cancellation logging
            await Task.Delay(50);
        }

        public int GetIterationCountFor(int companyId)
        {
            return _iterationsByCompany.TryGetValue(companyId, out var v) ? v : 0;
        }

        public void StopCompany(int companyId) => base.StopAndAwaitForCompany(companyId);

        public new int GetRunningTasksCount() => base.GetRunningTasksCount();
    }
}
