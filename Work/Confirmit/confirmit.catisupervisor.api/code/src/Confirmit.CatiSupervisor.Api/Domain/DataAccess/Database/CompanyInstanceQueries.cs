using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.Configuration;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class CompanyInstanceQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        private readonly DatabaseServerPropertiesProvider _databaseServerPropertiesProvider;
        private const string CatiDatabasePrefix = "ConfirmitCATIV15_";

        public CompanyInstanceQueries(
            ISqlConnectionProvider sqlConnectionProvider, DatabaseServerPropertiesProvider databaseServerPropertiesProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
            _databaseServerPropertiesProvider = databaseServerPropertiesProvider;
        }

        public async Task<bool> IsMultimodeInstanceInitialized(int companyId)
        {
            await using var connection = _sqlConnectionProvider.DefaultInstanceConnection;
            var instanceServiceName = "Confirmit.CATI.Backend$" + companyId;
            var query = $"SELECT [ServiceName] FROM [BvBackendInstance] WHERE [ServiceName] = @InstanceServiceName";
            var result = await connection.ExecuteScalarAsync<string>(query, new { InstanceServiceName = instanceServiceName });

            return result != null;
        }

        public async Task<IReadOnlyList<int>> GetAllCatiCompanyIds()
        {
            await using var connection = _sqlConnectionProvider.DefaultInstanceConnection;
            var query = $"SELECT [ServiceName] FROM [BvBackendInstance]";
            var result = await connection.QueryAsync<string>(query);

            return result
                .Select(x => x.Split("$").Last())
                .Where(x => int.TryParse(x, out _))
                .Select(x => Convert.ToInt32(x))
                .ToList();
        }

        public async Task<int?> GetCatiDatabaseServerId(int companyId)
        {
            //need to check all cati servers because company record in confirmlog database could be already deleted, so we can't build connection as usual
            var sqlServers = ConfirmitConfiguration.CatiServers;
            foreach (var server in sqlServers)
            {
                var serverId = int.Parse(server.Key);

                if (await IsCatiDatabaseExist(serverId, companyId))
                    return serverId;
            }

            var defaultCatiServerId = 0;
            if (await IsCatiDatabaseExist(defaultCatiServerId, companyId))
                return defaultCatiServerId;

            return null;
        }

        public async Task<bool> IsCatiDatabaseExist(int serverId, int companyId)
        {
            var instanceCatiDatabaseName = CatiDatabasePrefix + companyId;

            await using var connection = _sqlConnectionProvider.GetMasterConnectionForSpecificServer(serverId);
            var query = "SELECT name FROM sys.databases WHERE [name] = @InstanceCatiDatabaseName";
            var result = await connection.ExecuteScalarAsync<string>(query, new { InstanceCatiDatabaseName = instanceCatiDatabaseName });

            return result != null;
        }

        public async Task RemoveCatiInstanceDatabase(int serverId, int companyId)
        {
            var instanceCatiDatabaseName = CatiDatabasePrefix + companyId;
            
            var edition = await _databaseServerPropertiesProvider.GetEngineEdition(serverId);
            var query = edition is EngineEdition.AzureSql or EngineEdition.AzureManagedInstance
                ? string.Empty
                : $"ALTER DATABASE [{instanceCatiDatabaseName}] SET OFFLINE WITH ROLLBACK IMMEDIATE;\r\n" +
                  $"ALTER DATABASE [{instanceCatiDatabaseName}] SET ONLINE;\r\n";
            
            query += $"DROP DATABASE [{instanceCatiDatabaseName}];";

            await using var connection = _sqlConnectionProvider.GetMasterConnectionForSpecificServer(serverId);
            await connection.ExecuteAsync(query);
        }

        public async Task RemoveCatiDatabaseFromCleanupList(int companyId)
        {
            var connectionInfo = DbLib.GetConfirmConnectInfo();

            await using var cn = SqlConnectionBuilder.GetSqlConnectionWitDatabase(connectionInfo);

            string cmdText = "DELETE FROM [DeletedCatiDatabases] WHERE [CompanyId] = @CompanyId";
            await cn.QueryAsync(cmdText, new { CompanyId = companyId });
        }
    }
}
