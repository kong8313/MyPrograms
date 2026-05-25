using System;
using System.Threading.Tasks;

namespace Confirmit.Cati.Agent.BackgroundTasks
{
    /// <summary>
    /// Abstraction for managing database locks during background task execution.
    /// Allows testing of background task logic without requiring actual database connections.
    /// </summary>
    public interface IDatabaseLockManager
    {
        /// <summary>
        /// Attempts to acquire a database lock and execute the provided work if successful.
        /// </summary>
        /// <param name="companyId">Company ID for the lock</param>
        /// <param name="resourceName">Name of the resource to lock</param>
        /// <param name="owner">Owner identifier for the lock</param>
        /// <param name="sleepTimeout">Lock timeout duration</param>
        /// <param name="work">Work to execute if lock is acquired</param>
        /// <returns>True if lock was acquired and work executed; false otherwise</returns>
        Task<bool> TryExecuteWithLock(
            int companyId,
            string resourceName,
            string owner,
            TimeSpan sleepTimeout,
            Func<Task> work);
    }
}
