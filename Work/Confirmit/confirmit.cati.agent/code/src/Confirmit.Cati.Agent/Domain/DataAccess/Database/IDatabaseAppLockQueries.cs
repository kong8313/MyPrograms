using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Models.Database;
using Microsoft.Data.SqlClient;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database
{
    public interface IDatabaseAppLockQueries
    {
        Task<int> GetExclusiveLock(
            SqlConnection connection,
            string resourceName,
            int lockTimeout,
            int waitPeriod,
            string resourceOwner,
            int commandExecutionTimeout);

        Task<int> ReleaseLock(SqlConnection connection, string resourceName, bool successful, bool deleteFromBvAppLock);

        Task<BvAppLocksEntity> WhoLocked(SqlConnection connection, string resourceName);
    }
}
