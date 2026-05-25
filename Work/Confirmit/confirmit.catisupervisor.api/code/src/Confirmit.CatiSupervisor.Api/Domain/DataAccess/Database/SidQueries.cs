using System.Data;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;

public class SidQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;
    private readonly IUserInfoProvider _userInfoProvider;

    public SidQueries(ISqlConnectionProvider sqlConnectionProvider, IUserInfoProvider userInfoProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
        _userInfoProvider = userInfoProvider;
    }

    public async Task<int> GetNewSid()
    {
        return await GetNewSid(_userInfoProvider.CompanyId);
    }
    
    public async Task<int> GetNewSid(int companyId)
    {
        using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            var parameters = new DynamicParameters();
            parameters.Add("@ReturnValue", DbType.Int32, direction: ParameterDirection.ReturnValue);
            var call = await connection.QuerySingleOrDefaultAsync("BvSpGetNewSID", parameters, commandType: CommandType.StoredProcedure);
            return parameters.Get<int>("@ReturnValue");
        }
    }
}