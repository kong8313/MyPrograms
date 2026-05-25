using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class CompanyQueries : ICompanyQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public CompanyQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<Company> TryGetByAliasAsync(string alias)
        {
            var query = @"SELECT [companyid] as [Id], [Name] as [Name], [CatiCompanyIdentifier] as [Alias]
                                FROM [dbo].[company] 
                                WHERE CatiCompanyIdentifier = @companyAlias";

            using (var connection = _sqlConnectionProvider.ConfirmlogConnection)
            {
                return await connection.QuerySingleOrDefaultAsync<Company>(query, new { companyAlias = alias });
            }
        }

        public async Task<Company> TryGetByIdAsync(int id)
        {
            var query = @"SELECT [companyid] as [Id], [Name] as [Name], [CatiCompanyIdentifier] as [Alias]
                                FROM [dbo].[company] 
                                WHERE companyid = @CompanyId";

            using (var connection = _sqlConnectionProvider.ConfirmlogConnection)
            {
                return await connection.QuerySingleOrDefaultAsync<Company>(query, new { CompanyId = id });
            }
        }
    }
}
