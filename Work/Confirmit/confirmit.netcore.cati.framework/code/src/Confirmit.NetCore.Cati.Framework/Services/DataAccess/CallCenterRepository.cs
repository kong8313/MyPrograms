using System.Threading.Tasks;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Dapper;

namespace Confirmit.NetCore.Cati.Framework.Services.DataAccess
{
    public class CallCenterRepository : ICallCenterRepository
    {
        public async Task<CallCenter> GetDefaultCallCenter(int companyId)
        {
            var connectInfo = companyId == 0 ? DbLib.GetCatiDefaultConnectInfo() : DbLib.GetCatiConnectInfo(companyId);

            const string sql = @"SELECT 
                ID, 
                Name, 
                LocalTimezoneId
                FROM [dbo].[BvCallCenter]
                WHERE IsDefault=1";

            using (var sqlConnection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(connectInfo))
            {
                sqlConnection.OpenWithRetry();

                return await sqlConnection.QuerySingleOrDefaultAsync<CallCenter>(sql);
            }
        }
    }
}
