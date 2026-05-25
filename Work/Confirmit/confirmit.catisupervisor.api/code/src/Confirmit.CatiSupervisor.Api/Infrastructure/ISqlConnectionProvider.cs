using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    public interface ISqlConnectionProvider
    {
        SqlConnection MasterConnection { get; }
        SqlConnection ConfirmlogConnection { get; }
        SqlConnection ConfirmConnection { get; }
        SqlConnection AuthenticationConnection { get; }
        SqlConnection DefaultInstanceConnection { get; }
        SqlConnection GetConnectionForSpecificCompany(int companyId, bool openConnection = true);
        SqlConnection GetReadonlyConnectionForSpecificCompany(int companyId, bool openConnection = true);
        SqlConnection GetMasterConnectionForSpecificServer(int companyId);
        SqlConnection GetSurveyConnection(string projectId);
        string GetSchema(string projectId);
    }
}