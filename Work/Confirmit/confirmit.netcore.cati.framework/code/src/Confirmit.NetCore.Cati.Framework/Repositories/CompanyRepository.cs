using System.Threading.Tasks;
using Confirmit.Databases;
using Confirmit.DataServices.RDataAccess;
using Confirmit.NetCore.Cati.Framework.Repositories.SystemSettings;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Confirmit.NetCore.Cati.Framework.Repositories
{
    public class CompanyRepository
    {
        public string GetCompanyName(int companyId)
        {
            var query = "SELECT [Name] FROM [company] WHERE [companyid] = @CompanyId";

            using (var connection = new SqlConnection(DbLib.GetConfirmlogConnectInfo().GetConnectString()))
            {
                return connection.QuerySingleOrDefault<string>(query, new { CompanyId = companyId });
            }
        }
    }
}