using System;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace Confirmit.Cati.Agent.Domain.Services
{
    public class DatabaseLockService : IDisposable, IAsyncDisposable
    {
        private SqlConnection _sqlConnection;
        private bool _isLockHeld;

        private readonly string _resourceName;

        //In milliseconds
        private readonly int _lockTimeout;

        //In milliseconds
        private readonly int _period;

        private readonly bool _deleteOnDispose;

        private readonly string _owner = string.Empty;

        private readonly IDatabaseAppLockQueries _databaseAppLockQueries;
        private readonly ILogger _logger;

        public static DatabaseLockService CreateLock(
            IDatabaseAppLockQueries databaseAppLockQueries,
            ILogger logger,
            ISqlConnectionProvider sqlConnectionProvider,
            string resourceName,
            string owner,
            TimeSpan lockTimeout,
            bool deleteOnDispose = false,
            int companyId = 0)
        {
            return new DatabaseLockService(databaseAppLockQueries, logger, sqlConnectionProvider, resourceName, owner, (int)lockTimeout.TotalMilliseconds, 0, deleteOnDispose, companyId);
        }

        public static DatabaseLockService CreatePeriodicalLock(
            IDatabaseAppLockQueries databaseAppLockQueries,
            ILogger logger,
            ISqlConnectionProvider sqlConnectionProvider,
            string resourceName,
            string owner,
            TimeSpan period,
            int companyId = 0)
        {
            return new DatabaseLockService(databaseAppLockQueries, logger, sqlConnectionProvider, resourceName, owner, 0, (int)period.TotalMilliseconds, false, companyId);
        }

        private DatabaseLockService(
            IDatabaseAppLockQueries databaseAppLockQueries,
            ILogger logger,
            ISqlConnectionProvider sqlConnectionProvider,
            string resourceName,
            string owner,
            int lockTimeout,
            int period,
            bool deleteOnDispose,
            int companyId)
        {
            if (string.IsNullOrEmpty(resourceName))
            {
                throw new ArgumentNullException("resourceName");
            }

            if (string.IsNullOrEmpty(owner))
            {
                throw new ArgumentNullException("owner");
            }

            _resourceName = resourceName;
            _owner = owner;
            _lockTimeout = lockTimeout;
            _period = period;
            _deleteOnDispose = deleteOnDispose;

            _databaseAppLockQueries = databaseAppLockQueries;
            _logger = logger;

            _sqlConnection = companyId == 0 ? sqlConnectionProvider.GetCatiDefaultInstanceConnection() : sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        }

        public bool IsPeriodical
        {
            get { return _period != 0; }
        }

        public async Task EnterLock()
        {
            if (await TryEnterLock())
            {
                return;
            }

            var bvAppLocksEntity = await _databaseAppLockQueries.WhoLocked(_sqlConnection, _resourceName);

            throw new TimeoutException(
                string.Format(
                    "The lock request for resource {0} timed out. LockTimeout = {1}. Resource name = {2}, Enter time = {3}, Leave time = {4}, IsLockHeld = {5}, Server name = {6}, Resource owner = {7}",
                    _resourceName,
                    _lockTimeout,
                    bvAppLocksEntity.ResourceName,
                    bvAppLocksEntity.TimeLockEnter,
                    bvAppLocksEntity.TimeLockLeave,
                    bvAppLocksEntity.IsLockHeld,
                    bvAppLocksEntity.ServerName,
                    bvAppLocksEntity.ResourceOwner
                ));
        }

        public async Task<bool> TryEnterLock()
        {
            // lock is successfully created already;
            if (_isLockHeld)
            {
                return true;
            }
                        
            try
            {
                var result = await _databaseAppLockQueries.GetExclusiveLock(
                    _sqlConnection,
                    _resourceName,
                    _lockTimeout,
                    _period,
                    _owner,
                    _sqlConnection.ConnectionTimeout + _lockTimeout);

                _isLockHeld = ValidateGetLockResult(result, _resourceName, _lockTimeout);
                
                return _isLockHeld;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error on TryEnterLock");

                var bvAppLocksEntity = await _databaseAppLockQueries.WhoLocked(_sqlConnection, _resourceName);

                var result = string.Format(
                       "The lock request for resource {0} timed out. LockTimeout = {1}. Resource name = {2}, Enter time = {3}, Leave time = {4}, IsLockHeld = {5}, Server name = {6}, Resource owner = {7}",
                       _resourceName,
                       _lockTimeout,
                       bvAppLocksEntity.ResourceName,
                       bvAppLocksEntity.TimeLockEnter,
                       bvAppLocksEntity.TimeLockLeave,
                       bvAppLocksEntity.IsLockHeld,
                       bvAppLocksEntity.ServerName,
                       bvAppLocksEntity.ResourceOwner);

                throw new Exception(result, ex);
            }
        }

        private async Task ReleaseConnection()
        {
            try
            {
                if (_sqlConnection != null)
                {
                    await _sqlConnection.CloseAsync();
                    var connection = _sqlConnection;
                    _sqlConnection = null;
                    await connection.DisposeAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred during release connection");
            }
        }

        private async Task ReleaseLock(bool lockResult)
        {
            try
            {
                var result = await _databaseAppLockQueries.ReleaseLock(_sqlConnection, _resourceName, lockResult, _deleteOnDispose).ConfigureAwait(false);
                ValidateReleaseLockResult(result, _resourceName);
            }
            catch (Exception)
            {
                // We should remove this connection from pool, 
                // otherwise connection will be returned to pool and will be reseted( released ) during next delivering of it connection.
                SqlConnection.ClearPool(_sqlConnection);
                throw;
            }
        }
        
        public async ValueTask DisposeAsync()
        {
            try
            {
                //release managed resources
                if (_isLockHeld)
                {
                    try
                    {
                        await ReleaseLock(true);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error occurred during release sql app lock");
                    }
                }

                await ReleaseConnection();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred in Dispose method");
            }
        }

        public void Dispose()
        {
            DisposeAsync().ConfigureAwait(false).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Checks the result of sp_releaseapplock.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="resourceName">The name of locked resource</param>
        private void ValidateReleaseLockResult(int result, string resourceName)
        {
            switch (result)
            {
                case 0: // Lock was successfully released.
                    break;

                case -999: // Indicates a parameter validation or other call error.
                    throw new Exception($"A parameter validation or other call error releasing a lock from resource {resourceName}.");
                default:
                    if (result >= 0)
                    {
                        _logger.LogWarning($"Unknown result code ({result}) returned releasing placing a lock from resource {resourceName} using sp_releaseapplock.");
                    }
                    else
                    {
                        throw new Exception($"Unknown error code ({result}) returned while releasing a lock from resource {resourceName} using sp_releaseapplock.");
                    }

                    break;
            }
        }

        /// <summary>
        /// Checks the result of sp_getapplock.
        /// </summary>
        /// <param name="result">The result.</param>
        /// <param name="resourceName">The name of locked resource</param>
        /// <param name="lockTimeout">Timeout we want to lock</param>
        private bool ValidateGetLockResult(int result, string resourceName, int lockTimeout)
        {
            bool lockResult = false;

            switch (result)
            {
                case 0: // The lock was successfully granted synchronously.
                    lockResult = true;
                    break;
                case 1: // The lock was granted successfully after waiting for other incompatible locks to be released.
                    lockResult = true;
                    break;
                case 2: // Period of periodical lock is not expired
                    break;
                case -1: // The lock request timed out.
                    if (lockTimeout != 0)
                    {
                        throw new TimeoutException($"The lock request for resource {resourceName} timed out. LockTimeout = {lockTimeout}");
                    }

                    break;
                case -2: // The lock request was canceled.
                    throw new Exception($"The lock request for resource {resourceName} was canceled.");
                case -3: // The lock request was chosen as a deadlock victim.
                    throw new Exception($"The lock request for resource {resourceName} was chosen as a deadlock victim.");
                case -999: // Indicates a parameter validation or other call error.
                    throw new Exception($"A parameter validation or other call error while placing a lock on resource {resourceName}.");
                default:
                    if (result >= 0)
                    {
                        _logger.LogWarning($"Unknown result code ({result}) returned while placing a lock on resource {resourceName} using sp_getapplock.");
                    }
                    else
                    {
                        throw new Exception($"Unknown error code ({result}) returned while placing a lock on resource {resourceName} using sp_getapplock.");
                    }

                    break;
            }

            return lockResult;
        }
    }
}
