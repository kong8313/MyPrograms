using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Services;
using Dapper;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database
{
    public class CompanyQueries : ICompanyQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public CompanyQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<List<int>> GetAllConfirmitCompanyIds()
        {
            await using var connection = _sqlConnectionProvider.GetConfirmlogConnection();

            var query = "SELECT [companyid] FROM [company]";
            var result = await connection.QueryAsync<int>(query);
            return result.ToList();
        }

        public async Task<bool> IsConfirmitCompanyExist(int companyId)
        {
            await using var connection = _sqlConnectionProvider.GetConfirmlogConnection();

            var query = "SELECT COUNT(*) FROM [company] WHERE [companyid]=@CompanyId";
            var result = await connection.QuerySingleAsync<int>(query, new { CompanyId = companyId });
            return result > 0;
        }

        public async Task<bool> IsCatiInstanceExist(int companyId)
        {
            await using var connection = _sqlConnectionProvider.GetCatiDefaultInstanceConnection();

            var query = "SELECT COUNT(*) FROM  [BvBackendInstance] WHERE [ServiceName]=@ServiceName";
            var result = await connection.QuerySingleAsync<int>(query, new { ServiceName = "Confirmit.CATI.Backend$" + companyId });
            return result > 0;
        }

        public async Task<List<int>> GetCatiInstanceIds()
        {
            await using var connection = _sqlConnectionProvider.GetCatiDefaultInstanceConnection();

            var query = "SELECT [ServiceName] FROM [BvBackendInstance]";
            var result = await connection.QueryAsync<string>(query);
            return result.Select(x => Convert.ToInt32(x["Confirmit.CATI.Backend$".Length..])).ToList();
        }
        
        public async Task<string> GetCompanyName(int companyId)
        {
            var query = "SELECT [Name] FROM [company] WHERE [companyid] = @CompanyId";
        
            await using var connection = _sqlConnectionProvider.GetConfirmlogConnection();
        
            return await connection.QuerySingleOrDefaultAsync<string>(query, new { CompanyId = companyId });
        }
    }
}