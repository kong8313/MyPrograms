using Confirmit.Configuration;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Microsoft.Data.SqlClient;
using System;
using System.Linq;

namespace Confirmit.CatiInterviewer.Api.DAL.Extentions
{
    public static class SqlConnectionBuilderExtensions
    {
        public static SqlConnection GetConnectionWithCustomRetry(ConnectInfo connectInfo)
        {
            var transientErrors = SqlExceptionExtensions.GetTransientErrors().ToList();

            transientErrors.Add(-2); //timeout error

            var connection = SqlConnectionBuilder.GetSqlConnection(connectInfo);

            connection.RetryLogicProvider = SqlConfigurableRetryFactory.CreateExponentialRetryProvider(new SqlRetryLogicOption
            {
                NumberOfTries = 3,
                DeltaTime = TimeSpan.FromMilliseconds(10),
                MaxTimeInterval = TimeSpan.FromSeconds(10),
                TransientErrors = transientErrors
            });

            return connection;
        }

        public static (SqlConnection Connection, ConnectInfo ConnectInfo) GetSurveyAdminConnectionWithRetry(
        string projectId,
        DatabaseConstants.DatabaseType databaseType = DatabaseConstants.DatabaseType.Production)
        {
            var connectInfo = DbLib.GetSurveyAdminConnectInfo(projectId, databaseType);
            var connection = SqlConnectionBuilderExtensions.GetConnectionWithCustomRetry(connectInfo);

            return (connection, connectInfo);
        }
    }
}
