using Confirmit.Cati.Agent.Domain.Models;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Microsoft.Data.SqlClient;

namespace Confirmit.Cati.Agent.Domain.Services
{
    public class SqlConnectionProvider : ISqlConnectionProvider
    {
        public SqlConnection GetCatiDefaultInstanceConnection()
        {
            var connection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(DbLib.GetCatiDefaultConnectInfo());

            connection.OpenWithRetry();
            return connection;
        }

        public SqlConnection GetConfirmlogConnection()
        {
            var connection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(DbLib.GetConfirmlogConnectInfo());

            connection.OpenWithRetry();
            return connection;
        }
        
        public SqlConnection GetConnectionForSpecificCompany(int companyId)
        {
            var connection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(DbLib.GetCatiConnectInfo(companyId));

            connection.OpenWithRetry();
            return connection;
        }

        public SurveyConnectionInfo GetSurveyConnectionInfo(string projectId)
        {
            var connection = SqlConnectionBuilder.GetSqlConnectionWitDatabase(DbLib.GetSurveyAdminConnectInfo(projectId, DatabaseConstants.DatabaseType.Production));
            var schemaName = DbLib.GetSurveySchemaName(projectId, DatabaseConstants.DatabaseType.Production);

            connection.OpenWithRetry();
            return new SurveyConnectionInfo(connection, schemaName);
        }
    }
}