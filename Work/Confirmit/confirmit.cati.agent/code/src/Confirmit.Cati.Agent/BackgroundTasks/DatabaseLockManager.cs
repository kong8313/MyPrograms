using System;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.Cati.Agent.Domain.Services;
using Microsoft.Extensions.Logging;

namespace Confirmit.Cati.Agent.BackgroundTasks
{
    /// <summary>
    /// Production implementation of IDatabaseLockManager that uses DatabaseLockService
    /// to acquire database locks before executing work.
    /// </summary>
    internal class DatabaseLockManager : IDatabaseLockManager
    {
        private readonly IDatabaseAppLockQueries _databaseAppLockQueries;
        private readonly ILogger<DatabaseLockManager> _logger;
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public DatabaseLockManager(
            IDatabaseAppLockQueries databaseAppLockQueries,
            ILogger<DatabaseLockManager> logger,
            ISqlConnectionProvider sqlConnectionProvider)
        {
            _databaseAppLockQueries = databaseAppLockQueries;
            _logger = logger;
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<bool> TryExecuteWithLock(
            int companyId,
            string resourceName,
            string owner,
            TimeSpan sleepTimeout,
            Func<Task> work)
        {
            await using (var dbLock = DatabaseLockService.CreatePeriodicalLock(
                           _databaseAppLockQueries,
                           _logger,
                           _sqlConnectionProvider,
                           resourceName,
                           owner,
                           sleepTimeout,
                           companyId))
            {

                if (await dbLock.TryEnterLock())
                {
                    await work();
                    return true;
                }

                return false;
            }
        }
    }
}
