using System.Data;
using System.Data.SqlClient;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Microsoft.Data.SqlClient;
using SqlConnection = Microsoft.Data.SqlClient.SqlConnection;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemorySqlConnectionProvider : ISqlConnectionProvider
    {
        class DbConnectionStub: IDbConnection
        {
            public void Dispose()
            {
            }

            public IDbTransaction BeginTransaction()
            {
                return new DbTransactionStub();
            }

            public IDbTransaction BeginTransaction(IsolationLevel il)
            {
                return BeginTransaction();
            }

            public void ChangeDatabase(string databaseName)
            {
            }

            public void Close()
            {
            }

            public IDbCommand CreateCommand()
            {
                return null;
            }

            public void Open()
            {
            }

            public string ConnectionString { get; set; }
            public int ConnectionTimeout { get; set; }
            public string Database { get; set; }
            public ConnectionState State { get; set; }
        }
        class DbTransactionStub: IDbTransaction
        {
            public void Dispose()
            {
            }

            public void Commit()
            {
            }

            public void Rollback()
            {
            }

            public IDbConnection Connection { get; set; }
            public IsolationLevel IsolationLevel { get; set; }
        }

        public SqlConnection MasterConnection { get; }
        public SqlConnection DefaultInstanceConnection { get; }
        public SqlConnection ConfirmlogConnection { get; }
        public SqlConnection ConfirmlogReadOnlyConnection { get; }

        public IDbConnection GetConnectionForSpecificCompany(int companyId)
        {
            return new DbConnectionStub();
        }

        public SurveyConnectionInfo GetSurveyConnectionInfo(string projectId)
        {
            throw new System.NotImplementedException();
        }
    }
}