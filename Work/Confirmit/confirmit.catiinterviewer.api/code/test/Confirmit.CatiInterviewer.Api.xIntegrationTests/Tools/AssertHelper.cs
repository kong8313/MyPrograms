using System;
using System.Threading;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xIntegrationTests.Tools
{
    public static class AssertHelper
    {
        public static async Task WaitForAsync(Func<bool> condition)
        {
            var deadline = DateTime.UtcNow.Add(TimeSpan.FromSeconds(15));

            while (!condition() && DateTime.UtcNow <= deadline)
            {
                await Task.Delay(TimeSpan.FromMilliseconds(50));
            }
        }
    }
}
