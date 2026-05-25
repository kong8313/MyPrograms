using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Services;
using Confirmit.CatiInterviewer.WorkflowEngine.Common;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class SubscribableTaskExecutorDecorator : ITaskExecutor
    {
        private readonly ITaskExecutor _taskExecutor;

        public SubscribableTaskExecutorDecorator(ITaskExecutor taskExecutor)
        {
            _taskExecutor = taskExecutor;
        }

        public Dictionary<string, Func<string, Task>> BeforeTriggers = new Dictionary<string, Func<string, Task>>();
        public Dictionary<string, Func<string, Task>> AfterTriggers = new Dictionary<string, Func<string, Task>>();

        public void Execute(string name, Func<Task> task)
        {
            _taskExecutor.Execute(name, () => ExecuteTask(name, task));
        }

        public Task Await()
        {
            return (_taskExecutor as AwaitableTaskExecutor).Await();
        }

        private async Task ExecuteTask(string name, Func<Task> task)
        {
            if (BeforeTriggers.TryGetValue(name, out var beforeTrigger))
            {
                await beforeTrigger(name);
            }

            await task();

            if (AfterTriggers.TryGetValue(name, out var afterTrigger))
            {
                await afterTrigger(name);
            }

        }
    }
}