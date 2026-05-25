using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class SupervisorSettingsQueries : ISupervisorSettingsQueries
    {
        private readonly ISqlConnectionProvider _connectionProvider;

        public SupervisorSettingsQueries(ISqlConnectionProvider connectionProvider)
        {
            _connectionProvider = connectionProvider;
        }

        public async Task<BvSupervisorSettings> Read(int companyId, string settingType, string userName)
        {
            using var connection = companyId > 0
                ? _connectionProvider.GetConnectionForSpecificCompany(companyId)
                : _connectionProvider.DefaultInstanceConnection;
            return await Read(connection, settingType, userName);
        }

        public async Task Write(int companyId, string settingType, string userName, string value)
        {
            using var connection = companyId > 0
                ? _connectionProvider.GetConnectionForSpecificCompany(companyId)
                : _connectionProvider.DefaultInstanceConnection;
            await Write(connection, settingType, userName, value);
        }

        private async Task<BvSupervisorSettings> Read(SqlConnection connection, string settingType, string userName)
        {
            var sql = "SELECT * FROM BvSupervisorSettings";
            sql += GetWhereString(userName);

            return await connection.QuerySingleOrDefaultAsync<BvSupervisorSettings>(sql, new { settingType, userName });
        }

        private async Task Write(SqlConnection connection, string settingType, string userName, string value)
        {
            var currentSetting = await Read(connection, settingType, userName);
            if (currentSetting == null)
            {
                var sql = "INSERT INTO BvSupervisorSettings (SettingType, Settings, UserName) VALUES (@settingType, @value, @userName)";
                await connection.ExecuteAsync(sql, new { settingType, value, userName });
            }
            else
            {
                var sql = "UPDATE BvSupervisorSettings SET Settings = @value";
                sql += GetWhereString(userName);
                await connection.ExecuteAsync(sql, new { settingType, value, userName });
            }
        }

        private string GetWhereString(string userName)
        {
            var sql = " WHERE SettingType = @settingType";
            if (!string.IsNullOrEmpty(userName))
            {
                sql += " AND UserName = @userName";
            }

            return sql;
        }
    }
}