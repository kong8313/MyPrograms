using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Dapper;
using DialerCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.NetCore.Cati.Framework.Services.DataAccess
{
    public class TimezoneRepository : ITimezoneRepository
    {
        public async Task<CustomTimezone> Get(int companyId, int timezoneId)
        {
            var connectInfo = companyId == 0 ? DbLib.GetCatiDefaultConnectInfo() : DbLib.GetCatiConnectInfo(companyId);

            const string sql = @"SELECT 
                ID, 
                Name, 
                Bias,
                DaylightType,
                StandardName,
                StandardStart,
                StandardDayOfWeek,
                StandardBias,
                DaylightName,
                DaylightStart,
                DaylightDayOfWeek,
                DaylightBias 
                FROM BvTimezone
                WHERE ID = @ID";

            using (var sqlConnection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(connectInfo))
            {
                sqlConnection.OpenWithRetry();

                return await sqlConnection.QuerySingleOrDefaultAsync<CustomTimezone>(sql, new { id = timezoneId });
            }
        }

        public async Task<List<CustomTimezone>> GetActiveTimezones(int companyId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(companyId);

            var connectInfo = DbLib.GetCatiConnectInfo(companyId);

            const string query = @"SELECT 
                ID, 
                Name, 
                Bias,
                DaylightType,
                StandardName,
                StandardStart,
                StandardDayOfWeek,
                StandardBias,
                DaylightName,
                DaylightStart,
                DaylightDayOfWeek,
                DaylightBias 
                FROM BvTimezone";

            using (var connection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(connectInfo))
            {
                connection.OpenWithRetry();

                var timezones = await connection.QueryAsync<CustomTimezone>(query);
                return timezones.ToList();
            }
        }
    }
}
