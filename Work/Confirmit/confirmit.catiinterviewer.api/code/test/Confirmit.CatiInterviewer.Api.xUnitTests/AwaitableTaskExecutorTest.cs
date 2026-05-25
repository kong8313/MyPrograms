using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Services;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests
{
    public class AwaitableTaskExecutorTest
    {
        [Fact]
        public async Task AwaitableTaskExecutorRemovesTasksAfterCompletion()
        {
            var executor = new AwaitableTaskExecutor();

            var updatedInTask = false;

            var task = Task.Factory.StartNew(() =>
            {
                Thread.Sleep(50);
                updatedInTask = true;
            });

            executor.Execute("", () => task);

            await task;

            Assert.True(updatedInTask);

            Assert.False(executor.AreThereTasks);
        }

        [Fact]
        public async Task AwaitableTaskExecutorRemovesFailedTasksAfterCompletion()
        {
            var executor = new AwaitableTaskExecutor();

            var task = Task.Factory.StartNew(() =>
            {
                Thread.Sleep(50);
                throw new Exception();
            });

            executor.Execute("", () => task);

            try
            {
                await task;
            }
            catch
            {
                // ignored
            }

            Assert.False(executor.AreThereTasks);
        }

        [Fact]
        public async Task AwaitableTaskExecutorCompletesAndRemovesSuccessfulTasksWhenAwaited()
        {
            var executor = new AwaitableTaskExecutor();

            var updatedInTask = false;

            var task = Task.Factory.StartNew(() =>
            {
                Thread.Sleep(50);
                updatedInTask = true;
            });

            executor.Execute("", () => task);

            await executor.Await();
            
            Assert.True(updatedInTask);

            Assert.False(executor.AreThereTasks);
        }

        [Fact]
        public async Task AwaitableTaskExecutorCompletesAndRemovesFailedTasksWhenAwaited()
        {
            var executor = new AwaitableTaskExecutor();

            var task = Task.Factory.StartNew(() =>
            {
                Thread.Sleep(50);
                throw new Exception();
            });

            executor.Execute("", () => task);

            await executor.Await();

            Assert.False(executor.AreThereTasks);
        }
    }
}
