using System.Data;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;

public class FiltersQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public FiltersQueries()
    {
        _sqlConnectionProvider = new SqlConnectionProvider();
    }

    public async Task<int> AddFilter(int companyId, string name, string description, int andOrOperator, int surveyId, int hidden)
    {
        await using var con = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        var param = new DynamicParameters();
        param.Add("SID", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
        param.Add("Name", name);
        param.Add("Description", description);
        param.Add("AndOrOperator", andOrOperator);
        param.Add("SurveySID", surveyId);
        param.Add("Hidden", hidden);
        await con.ExecuteAsync("BvSpFilter_Insert", commandType: CommandType.StoredProcedure, param: param);
        return param.Get<int>("SID");
    }

    public async Task<int> AddFilter(int companyId, BvFilters filter)
    {
        await using var con = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        var param = new DynamicParameters();
        param.Add("SID", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);
        param.AddDynamicParams(filter);
        await con.ExecuteAsync("BvSpFilter_Insert", commandType: CommandType.StoredProcedure, param: param);
        return param.Get<int>("SID");
    }

    public async Task AddFilterField(int companyId, BvFilterFields filterField)
    {
        await using var con = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        await con.ExecuteScalarAsync<int>("BvSpFilter_InsertField", commandType: CommandType.StoredProcedure, param: new {
            FilterSID = filterField.FilterSid,
            Table = filterField.Table,
            Column = filterField.Column,
            Type = filterField.Type,
            Sign = filterField.Sign,
            Value = filterField.Value,
            IsNeedCast = filterField.IsNeedCast
        });
    }
}
