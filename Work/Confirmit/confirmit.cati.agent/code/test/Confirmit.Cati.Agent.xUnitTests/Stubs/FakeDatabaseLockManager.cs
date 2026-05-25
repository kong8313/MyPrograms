using System;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.BackgroundTasks;

namespace Confirmit.Cati.Agent.xUnitTests.Stubs
{
    /// <summary>
    /// Fake implementation of IDatabaseLockManager for unit testing.
    /// Always acquires the lock successfully and executes work without database dependencies.
    /// </summary>
    internal class FakeDatabaseLockManager : IDatabaseLockManager
    {
        public int AcquireInvocationCount { get; private set; }
        public int FailureCount { get; private set; }
        public bool ShouldAcquireLock { get; set; } = true;
        public Func<int, bool> ShouldAcquireLockByCompany { get; set; }

        public int LastCompanyId { get; private set; }
        public string LastResourceName { get; private set; }
        public string LastOwner { get; private set; }
        public TimeSpan LastSleepTimeout { get; private set; }
        
        public async Task<bool> TryExecuteWithLock(
            int companyId,
            string resourceName,
            string owner,
            TimeSpan sleepTimeout,
            Func<Task> work)
        {
            AcquireInvocationCount++;
            LastCompanyId = companyId;
            LastResourceName = resourceName;
            LastOwner = owner;
            LastSleepTimeout = sleepTimeout;
            
            var acquire = ShouldAcquireLockByCompany?.Invoke(companyId) ?? ShouldAcquireLock;
            if (!acquire)
            {
                FailureCount++;
                return false;
            }
            
            // Execute work directly without any database lock
            await work();
            return true;
        }
    }
}
