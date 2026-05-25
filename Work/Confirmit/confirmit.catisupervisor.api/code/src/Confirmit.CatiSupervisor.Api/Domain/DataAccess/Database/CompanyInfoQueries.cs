using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class CompanyInfoQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public CompanyInfoQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<string> GetCompanyAlias(int companyId)
        {
            var query = "SELECT [CatiCompanyIdentifier] FROM [dbo].[company] WHERE [companyid] = @CompanyId";
            await using var connection = _sqlConnectionProvider.ConfirmlogConnection;
            return await connection.ExecuteScalarAsync<string>(query, new { CompanyId = companyId });
        }
    }
}
