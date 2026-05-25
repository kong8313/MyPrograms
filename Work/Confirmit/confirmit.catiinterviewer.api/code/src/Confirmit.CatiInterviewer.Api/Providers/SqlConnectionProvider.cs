using System.Data;
using Microsoft.Data.SqlClient;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.CatiInterviewer.Api.DAL.Extentions;

namespace Confirmit.CatiInterviewer.Api.Providers
{
    public class SqlConnectionProvider : ISqlConnectionProvider
    {
        private string _connectionString;

        public SqlConnectionProvider()
        {
            _connectionString = DbLib.GetCatiDefaultConnectInfo().GetConnectString();
        }

        public SqlConnection MasterConnection => GetSqlConnection("master");

        public SqlConnection DefaultInstanceConnection => GetSqlConnection();

        public SqlConnection ConfirmlogConnection
        {
            get
            {
                var connection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(DbLib.GetConfirmlogConnectInfo());

                OpenAndSetupConnection(connection);

                return connection;
            }
        }

        public SqlConnection ConfirmlogReadOnlyConnection
        {
            get  
            {  
                var connection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(DbLib.GetConfirmlogConnectInfo());  

                var builder = new SqlConnectionStringBuilder(connection.ConnectionString)  
                {  
                    ApplicationIntent = ApplicationIntent.ReadOnly  
                };  
                connection.ConnectionString = builder.ConnectionString;  
  
                OpenAndSetupConnection(connection);
  
                return connection;  
            }  
        }
        
        public IDbConnection GetConnectionForSpecificCompany(int companyId)
        {
            if (companyId == 0)
            {
                return DefaultInstanceConnection;
            }
            
            var connection =  SqlConnectionBuilder.GetSqlConnectionWitDatabase(DbLib.GetCatiConnectInfo(companyId));
            
            OpenAndSetupConnection(connection);
            
            return connection;
        }

        public SurveyConnectionInfo GetSurveyConnectionInfo(string projectId)
        {
            var (connection, connectInfo) = SqlConnectionBuilderExtensions.GetSurveyAdminConnectionWithRetry(projectId);
            return new SurveyConnectionInfo(connection, connectInfo.Schema);
        }

        private SqlConnection GetSqlConnection(string initialCatalog = null)
        {
            var connectionStringBuilder = new SqlConnectionStringBuilder(_connectionString);
            if (!string.IsNullOrEmpty(initialCatalog))
            {
                connectionStringBuilder.InitialCatalog = initialCatalog;
            }

            connectionStringBuilder.ApplicationName = "Confirmit.CatiInterviewer.Api";

            var connection = new SqlConnection(connectionStringBuilder.ConnectionString);

            OpenAndSetupConnection(connection);

            return connection;
        }

        // See https://stackoverflow.com/a/1150069/3107960 regarding XACT_ABORT ON
        private const string SetupQuery = @"
SET TRANSACTION ISOLATION LEVEL READ COMMITTED
SET XACT_ABORT ON";

        private void OpenAndSetupConnection(SqlConnection connection)
        {
            connection.OpenWithRetry();

            using (var command = new SqlCommand(SetupQuery, connection))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}
