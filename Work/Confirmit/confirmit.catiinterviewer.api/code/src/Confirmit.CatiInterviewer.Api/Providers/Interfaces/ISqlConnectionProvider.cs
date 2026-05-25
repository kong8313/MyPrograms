using System.Data;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiInterviewer.Api.Providers.Interfaces
{
    public interface ISqlConnectionProvider
    {
        SqlConnection MasterConnection { get; }
        SqlConnection DefaultInstanceConnection { get; }
        SqlConnection ConfirmlogConnection { get; }
        SqlConnection ConfirmlogReadOnlyConnection { get; }
        IDbConnection GetConnectionForSpecificCompany(int companyId);
        SurveyConnectionInfo GetSurveyConnectionInfo(string projectId);
    }

    public class SurveyConnectionInfo
    {
        public string SchemaName { get; }
        public SqlConnection Connection { get; }

        public SurveyConnectionInfo(SqlConnection connection, string schemaName = "dbo")
        {
            Connection = connection;
            SchemaName = schemaName;
        }
    }
}
