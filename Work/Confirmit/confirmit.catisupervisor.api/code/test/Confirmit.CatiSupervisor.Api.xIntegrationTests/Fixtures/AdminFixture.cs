using System;
using System.Threading.Tasks;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Fixtures
{
    public class AdminFixture : SystemSettingsFixture
    {
        private const string CatiDatabaseTemplateName = "ConfirmitCATIV15_";
        private string GetCatiInstanceDatabaseDatabase(int companyId) => CatiDatabaseTemplateName + companyId;
        private string GetConfirmConnectionString() => DbLib.GetConfirmConnectInfo().GetConnectString();

        private async Task AddEntryToDeletedCatiDatabases(int companyId)
        {
            await using var connection = new SqlConnection(GetConfirmConnectionString());

            var query = "INSERT INTO [DeletedCatiDatabases] VALUES(@CompanyId, @DeletedTime)";
            await connection.ExecuteAsync(query, new { CompanyId = companyId, DeletedTime = DateTime.Now });

        }
        public async Task<int> CreateTestCatiDatabase()
        {
            int companyId = 1000;

            while (await DoesCatiDatabaseExist(companyId))
            {
                companyId++;
            }

            await AddEntryToDeletedCatiDatabases(companyId);

            await using var connection = _sqlConnectionProvider.MasterConnection;

            var query = $"CREATE DATABASE {GetCatiInstanceDatabaseDatabase(companyId)}";
            await connection.ExecuteAsync(query);

            return companyId;
        }

        public async Task<bool> DoesCatiDatabaseExist(int companyId)
        {
            await using var connection = _sqlConnectionProvider.MasterConnection;

            var query = "SELECT name FROM sys.databases WHERE [name] = @InstanceCatiDatabaseName";
            var dbName = await connection.ExecuteScalarAsync<string>(query, new { InstanceCatiDatabaseName = GetCatiInstanceDatabaseDatabase(companyId) });

            return dbName != null;
        }

        public async Task<bool> DoesCompanyExistInDeletedCatiDatabases(int companyId)
        {
            await using var connection = new SqlConnection(GetConfirmConnectionString());

            var query = "SELECT COUNT(*) FROM [DeletedCatiDatabases] WHERE CompanyId = @CompanyId";
            int cnt = await connection.ExecuteScalarAsync<int>(query, new { CompanyId = companyId });

            return cnt > 0;
        }
    }
}
