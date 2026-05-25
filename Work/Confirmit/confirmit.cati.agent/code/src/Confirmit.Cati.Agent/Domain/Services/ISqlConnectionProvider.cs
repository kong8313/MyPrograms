using Confirmit.Cati.Agent.Domain.Models;
using Microsoft.Data.SqlClient;

namespace Confirmit.Cati.Agent.Domain.Services
{
    public interface ISqlConnectionProvider
    {
        SqlConnection GetCatiDefaultInstanceConnection();
        SqlConnection GetConfirmlogConnection();
        SqlConnection GetConnectionForSpecificCompany(int companyId);
        SurveyConnectionInfo GetSurveyConnectionInfo(string projectId);
    }
}