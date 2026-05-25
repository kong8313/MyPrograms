using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;
using Microsoft.Extensions.Hosting;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class AwaitableTaskExecutor : ITaskExecutor, IHostedLifecycleService
    {
        // We use it as a concurrent HashSet, so values are not used.
        private readonly ConcurrentDictionary<Task, byte> _tasks = new ConcurrentDictionary<Task, byte>();

        public bool AreThereTasks => _tasks.Count > 0;

        public void Execute(string name, Func<Task> taskBuilder)
        {
            var task = taskBuilder();

            _tasks.TryAdd(task, 0);

            task.ContinueWith(OnTaskComplete, TaskContinuationOptions.ExecuteSynchronously);
        }

        private bool OnTaskComplete(Task t)
        {
            return _tasks.TryRemove(t, out _);
        }

        public async Task Await()
        {
            while (AreThereTasks)
            {
                foreach (var task in _tasks.Keys)
                {
                    try
                    {
                        await task;
                    }
                    catch
                    {
                        // Should be logged inside task
                    }
                }
            }
        }

        Task IHostedLifecycleService.StoppingAsync(CancellationToken cancellationToken)
        {
            return Await();
        }
        
        Task IHostedService.StartAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        Task IHostedService.StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        Task IHostedLifecycleService.StartingAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        Task IHostedLifecycleService.StartedAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        Task IHostedLifecycleService.StoppedAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }
    }
}
