using System;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Microsoft.Data.SqlClient;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services
{
    public class DatabaseService
    {
        public SqlConnectionStringBuilder CatiConnectionString { get; private set; }
        public SqlConnectionStringBuilder ConfirmitConnectionString { get; private set; }
        public int CompanyId { get; private set; }

        private const string ConfirmlogDatabaseName = "confirmlog";

        private const string AppTestSqlInstanceNameEnvironmentVariable = "Confirmit__SQLServerName";
        private const string CatiSqlInstanceNameEnvironmentVariable = "CATI_SQL_INSTANCE_NAME";
        private const string ConfirmitSqlInstanceNameEnvironmentVariable = "CONFIRMIT_SQL_INSTANCE_NAME";

        public DatabaseService(int companyId)
        {
            CompanyId = companyId;

            CatiConnectionString = new SqlConnectionStringBuilder(DbLib.GetCatiDefaultConnectInfo().GetConnectStringWithDatabase());
            ConfirmitConnectionString = new SqlConnectionStringBuilder(DbLib.GetConfirmlogConnectInfo().GetConnectStringWithDatabase());
        }

        private SqlConnectionStringBuilder CreateSqlConnectionString(string localSqlInstanceNameEnvironmentVariable)
        {
            return new SqlConnectionStringBuilder
            {
                DataSource = GetDataSource(localSqlInstanceNameEnvironmentVariable),
                UserID = "sa",
                Password = "firm"
            };
        }

        private string GetDataSource(string localSqlInstanceNameEnvironmentVariable)
        {
            var dataSource = Environment.GetEnvironmentVariable(AppTestSqlInstanceNameEnvironmentVariable);
            if (string.IsNullOrWhiteSpace(dataSource))
            {
                dataSource = Environment.GetEnvironmentVariable(localSqlInstanceNameEnvironmentVariable);
                if (string.IsNullOrWhiteSpace(dataSource))
                {
                    dataSource = "localhost";
                }
            }

            return dataSource;
        }

        public void EnableCatiInConfirmitCompany(Company company)
        {
            SqlConnectionStringBuilder connectionString = new SqlConnectionStringBuilder(ConfirmitConnectionString.ConnectionString)
            {
                InitialCatalog = ConfirmlogDatabaseName
            };

            using (var cn = new SqlConnection(connectionString.ConnectionString))
            {
                cn.Open();

                var cmdText = $"SELECT Name FROM [company] WHERE companyId={CompanyId}";
                var cmd = new SqlCommand(cmdText, cn);
                var companyName = cmd.ExecuteScalar().ToString();

                cmdText = "UPDATE [company] SET " +
                          "[TelephonyEnabled] = @TelephonyEnabled, " +
                          "[PredictiveDiallingEnabled] = @PredictiveDiallingEnabled, " +
                          "[HasFusionInstance] = @HasFusionInstance, " +
                          "[CatiCompanyIdentifier] = @companyName, " +
                          "[MaxConcurrentInterviewers] = @MaxConcurrentInterviewers, " +
                          "[MaxIvrAgents] = @MaxIvrAgents " +
                          "WHERE companyId= @CompanyId";

                cmd = new SqlCommand(cmdText, cn);
                cmd.Parameters.AddWithValue("@TelephonyEnabled", company.TelephonyEnabled ? 1 : 0);
                cmd.Parameters.AddWithValue("@PredictiveDiallingEnabled", company.PredictiveDiallingEnabled ? 1 : 0);
                cmd.Parameters.AddWithValue("@HasFusionInstance", company.HasFusionInstance ? 1 : 0);
                cmd.Parameters.AddWithValue("@MaxConcurrentInterviewers", company.MaxConcurrentInterviewers);
                cmd.Parameters.AddWithValue("@MaxIvrAgents", company.MaxIvrAgents);
                cmd.Parameters.AddWithValue("@companyName", companyName);
                cmd.Parameters.AddWithValue("@CompanyId", CompanyId);

                cmd.ExecuteNonQuery();
            }
        }
    }
}
