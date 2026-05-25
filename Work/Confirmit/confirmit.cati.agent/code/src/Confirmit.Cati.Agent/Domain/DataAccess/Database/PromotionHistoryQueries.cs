using System;
using System.Data;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Common;
using Confirmit.Cati.Agent.Domain.Models.Database;
using Confirmit.Cati.Agent.Domain.Services;
using Dapper;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database;

public class PromotionHistoryQueries
{
    private readonly string[] _insertColumns =
    {
        "SurveyId",
        "FiredTime",
        "CallsToPromoteCount",
        "PromotedCallsCount",
        "CellId",
        "CellInfo",
        "quotaName"
    };

    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public PromotionHistoryQueries(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }
    
    public async Task Insert(int companyId, BvPromotionHistoryEntity promotionHistoryEntity)
    {
        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        var insertQuery = $"INSERT INTO [dbo].[BvPromotionHistory]({_insertColumns.StringJoin(format: "[{0}]")}) VALUES({_insertColumns.StringJoin(format: "@{0}")})";
        await connection.ExecuteAsync(insertQuery, promotionHistoryEntity);
    }

    public async Task<int> PromoteCalls(int companyId, int surveyId, int quotaId, int cellId, int promotedCallsCount, TimeSpan totalRunPeriod, int promotionPriority)
    {
        var procedure = "BvSpPromoteCalls";
        var parameters = new DynamicParameters();
        parameters.Add("@surveyId", surveyId, DbType.Int32, ParameterDirection.Input);
        parameters.Add("@quotaId", quotaId, DbType.Int32, ParameterDirection.Input);
        parameters.Add("@cellId", cellId, DbType.Int32, ParameterDirection.Input);
        parameters.Add("@promotionPriority", promotionPriority, DbType.Int32, ParameterDirection.Input);
        parameters.Add("@promotionCount", promotedCallsCount, DbType.Int32, ParameterDirection.Input);
        parameters.Add("@promotionTime", DateTime.UtcNow.Add(totalRunPeriod), DbType.DateTime, ParameterDirection.Input);
        parameters.Add("@ReturnValue", dbType: DbType.Int32, direction: ParameterDirection.ReturnValue);

        var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

        await connection.ExecuteScalarAsync<int>(procedure, parameters, commandType: CommandType.StoredProcedure);

        return parameters.Get<int>("@ReturnValue");
    }
}
