using System;
using Confirmit.Configuration;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    public class SqlConnectionProvider : ISqlConnectionProvider
    {
        public SqlConnection MasterConnection
        {
            get
            {
                var connStrBuilder = new SqlConnectionStringBuilder(DbLib.GetCatiDefaultConnectInfo().GetConnectString());
                connStrBuilder.InitialCatalog = "master";

                return new SqlConnection(connStrBuilder.ConnectionString);
            }
        }

        public SqlConnection DefaultInstanceConnection => new(DbLib.GetCatiDefaultConnectInfo().GetConnectString());

        public SqlConnection ConfirmlogConnection => new(DbLib.GetConfirmlogConnectInfo().GetConnectString());
        
        public SqlConnection ConfirmConnection => new(DbLib.GetConfirmConnectInfo().GetConnectString());

        public SqlConnection AuthenticationConnection => new(DbLib.GetAuthenticationConnectInfo().GetConnectString());

        public SqlConnection GetConnectionForSpecificCompany(int companyId, bool openConnection = true)
        {
            return GetConnectionForSpecificCompany(companyId, openConnection, false);
        }

        public SqlConnection GetReadonlyConnectionForSpecificCompany(int companyId, bool openConnection = true)
        {
            return GetConnectionForSpecificCompany(companyId, openConnection, true);
        }

        public SqlConnection GetMasterConnectionForSpecificServer(int serverId)
        {
            var connectionString = DbLib.GetCatiMasterConnectInfo(serverId).GetConnectString();

            return new SqlConnection(connectionString);
        }

        public string GetSchema(string projectId)
        {
            return DbLib.GetSurveySchemaName(projectId, DatabaseConstants.DatabaseType.Production);
        }

        public SqlConnection GetSurveyConnection(string projectId)
        {
            var surveyAdminConnectString = DbLib.GetSurveyAdminConnectInfo(projectId, DatabaseConstants.DatabaseType.Production).GetConnectString();
            var dbName = DbLib.GetSurveyDatabaseName(projectId, DatabaseConstants.DatabaseType.Production);
            var surveyDbConnectionString = new SqlConnectionStringBuilder(surveyAdminConnectString) {
                InitialCatalog = dbName
            };
            return new SqlConnection(surveyDbConnectionString.ToString());

            /*
            var dbName = DbLib.GetSurveyDatabaseName(projectId, DatabaseConstants.DatabaseType.Production);
            var dataSource = DbLib.GetSqlServerName(projectId);

            var catiConnectionString = new SqlConnectionStringBuilder(GetCatiDefaultConnectInfo().GetConnectString());
            var surveyDbConnectionString = new SqlConnectionStringBuilder
            {
                DataSource = dataSource,
                InitialCatalog = dbName,
                UserID = catiConnectionString.UserID,
                Password = catiConnectionString.Password,
                MaxPoolSize = catiConnectionString.MaxPoolSize
            };

            return new SqlConnection(surveyDbConnectionString.ToString());*/
        }


        private SqlConnection GetConnectionForSpecificCompany(int companyId, bool openConnection, bool readOnly)
        {
            if (companyId == 0)
            {
                throw new ArgumentException("Company id should not be zero.");
            }

            var conn = new SqlConnection(GetConnectionStringForSpecificCompany(companyId, readOnly));

            if (!openConnection)
                return conn;

            try
            {
                conn.Open();
            }
            catch (SqlException e) when (e.Number == 911 || e.Number == 4060) //911=Database does not exist. 4060=login failed for user.
            {
                DbLib.ClearCatiSqlServerIdCache(companyId);
                conn = new SqlConnection(GetConnectionStringForSpecificCompany(companyId, readOnly));
                conn.Open();
            }

            return conn;
        }

        private string GetConnectionStringForSpecificCompany(int companyId, bool readOnly)
        {
            var connectionInfo = DbLib.GetCatiConnectInfo(companyId);
            var builder = new SqlConnectionStringBuilder(connectionInfo.GetConnectString());
            if (readOnly)
                builder.ApplicationIntent = ApplicationIntent.ReadOnly;

            return builder.ConnectionString;
        }
    }
}