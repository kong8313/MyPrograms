using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.Cati.Framework.Services.Dialer;
using Dapper;
using DialerCommon;

namespace Confirmit.NetCore.Cati.Framework.Services.DataAccess
{
    public class DialerInfoRepository : IDialerInfoRepository
    {
        public async Task<DialerFeatures> GetSupportedFeatures(int companyId, int dialerId)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(companyId);

            var connectInfo = DbLib.GetCatiConnectInfo(companyId);

            const string sql = @"SELECT
                Features 
                FROM BvDialers
                WHERE Id = @id";

            using (var sqlConnection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(connectInfo))
            {
                sqlConnection.OpenWithRetry();

                var dialerFeatures = await sqlConnection.QuerySingleOrDefaultAsync<string>(sql, new { id = dialerId });
                var features = dialerFeatures != null ? JsonSerializer.Deserialize<DialerFeatures>(dialerFeatures) : null;
                return features;
            }
        }

        public async Task<List<DialerFeature>> GetOverridenFeatures(int companyId, int dialerId)
        {
            var connectInfo = companyId == 0 ? DbLib.GetCatiDefaultConnectInfo() : DbLib.GetCatiConnectInfo(companyId);

            const string sql = @"SELECT
                Name
                ,Value
                FROM BvDialerFeatures
                WHERE DialerId = @id";

            using (var sqlConnection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(connectInfo))
            {
                sqlConnection.OpenWithRetry();

                var dialerFeatures = await sqlConnection.QueryAsync<DialerFeature>(sql, new { id = dialerId });
                return dialerFeatures.ToList();
            }
        }
    }
}
