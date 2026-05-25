using System.Data;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Models.Database;
using Confirmit.Cati.Agent.Domain.Services;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database
{
    public class DatabaseAppLockQueries : IDatabaseAppLockQueries
    {
        private readonly IProcessAndEnvironmentInfo _processAndEnvironmentInfo;

        public DatabaseAppLockQueries(IProcessAndEnvironmentInfo processAndEnvironmentInfo)
        {
            _processAndEnvironmentInfo = processAndEnvironmentInfo;
        }

        public async Task<int> GetExclusiveLock(
            SqlConnection connection,
            string resourceName,
            int lockTimeout,
            int waitPeriod,
            string resourceOwner,
            int commandExecutionTimeout)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@ResourceName", resourceName);
            queryParameters.Add("@LockMode", "Exclusive");
            queryParameters.Add("@LockTimeout", lockTimeout);
            queryParameters.Add("@ServerName", _processAndEnvironmentInfo.MachineName);
            queryParameters.Add("@WaitPeriod", waitPeriod);
            queryParameters.Add("@ResourceOwner", resourceOwner);
            queryParameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await connection.QueryAsync<int>("BvSpGetAppLock", queryParameters, commandTimeout: commandExecutionTimeout, commandType: CommandType.StoredProcedure);
            return queryParameters.Get<int>("ReturnValue");
        }

        /// <summary>
        /// Releases app lock previously taken by GetExclusiveLock()
        /// </summary>
        /// <param name="resourceName"></param>
        /// <param name="successful"></param>
        /// <param name="deleteFromBvAppLock"></param>
        /// <returns></returns>
        public async Task<int> ReleaseLock(SqlConnection connection, string resourceName, bool successful, bool deleteFromBvAppLock)
        {
            var queryParameters = new DynamicParameters();
            queryParameters.Add("@ResourceName", resourceName);
            queryParameters.Add("@Succesfull", successful);
            queryParameters.Add("@DeleteFromBvAppLocks", deleteFromBvAppLock);
            queryParameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

            await connection.QueryAsync<int>("BvSpReleaseAppLock", queryParameters, commandType: CommandType.StoredProcedure).ConfigureAwait(false);
            return queryParameters.Get<int>("ReturnValue");
        }

        public async Task<BvAppLocksEntity> WhoLocked(SqlConnection connection, string resourceName)
        {
            var query = "SELECT * FROM dbo.[BvAppLocks] WHERE ResourceName=@ResourceName";
            return await connection.QueryFirstAsync<BvAppLocksEntity>(query, new { ResourceName = resourceName });
        }
    }
}
