using System.Collections.Generic;
using System.Collections.Immutable;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Services.Quota;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys.Quotas;

public class SeQuotaQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public SeQuotaQueries(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }
    
    public async Task<BvSurveyQuota> GetQuotaById(string projectId, int surveyId, int quotaId)
    {
        var schema = _sqlConnectionProvider.GetSchema(projectId);
        await using var sqlConnection = _sqlConnectionProvider.GetSurveyConnection(projectId);
        string query =
            @$"SELECT * 
           FROM {schema}.[quotas]
           WHERE [quotaid] = @QuotaId AND [iscati] > 0";
        // iscati = 0 -> No quota in cati at all

        await using var reader = await sqlConnection.ExecuteReaderAsync(query, new { QuotaId = quotaId });
        await reader.ReadAsync();
        return await GetQuotaEntity(projectId, schema, surveyId, reader);
    }
    
    public async Task<BvSurveyQuotaCell> GetCellById(
        string projectId, int surveyId, int quotaId, int cellId, List<string> dataFieldNames)
    {
        var schema = _sqlConnectionProvider.GetSchema(projectId);
        var quotaTableName = await GetQuotaTableName(projectId, quotaId);
        await using var sqlConnection = _sqlConnectionProvider.GetSurveyConnection(projectId);
        string query = $@"SELECT * 
                FROM {schema}.[{quotaTableName}]
                WHERE [quotaid] = @CellId";

        await using var reader = await sqlConnection.ExecuteReaderAsync(query, new { CellId = cellId });
        await reader.ReadAsync();
        return GetQuotaCellEntity(reader, surveyId, quotaId, dataFieldNames);
    }

    public async Task<IEnumerable<BvSurveyQuotaCell>> GetAllCellsByQuota(
        string projectId, int surveyId, int quotaId, List<string> quotaFields)
    {
        var schema = _sqlConnectionProvider.GetSchema(projectId);
        var quotaTableName = await GetQuotaTableName(projectId, quotaId);

        if (string.IsNullOrWhiteSpace(quotaTableName)) return null;

        var surveyQuotaCells = new List<BvSurveyQuotaCell>();
        await using var sqlConnection = _sqlConnectionProvider.GetSurveyConnection(projectId);
        string query = $@"SELECT * FROM {schema}.{quotaTableName}";
        
        await using var reader = await sqlConnection.ExecuteReaderAsync(query, new { QuotaId = quotaId });

        while (await reader.ReadAsync())
        {
            surveyQuotaCells.Add(GetQuotaCellEntity(reader, surveyId, quotaId, quotaFields));
        }

        return surveyQuotaCells;
    }

    public async Task<Dictionary<string, IReadOnlyList<(int CellId, int BalancingPriority)>>> GetQuotaCellsWithBalancingPriority(string projectId, List<QuotaCellWithAggregatedData> quotaCells, List<BvQuotaBalancing> balancedQuotas)
    {
        await using var connection = _sqlConnectionProvider.GetSurveyConnection(projectId);
        var schemaName = _sqlConnectionProvider.GetSchema(projectId);
        var quotaCellsByQuota = quotaCells.GroupBy(x => x.QuotaName).ToList();

        var result = new Dictionary<string, IReadOnlyList<(int CellId, int BalancingPriority)>>();

        foreach (var quotaGroup in quotaCellsByQuota)
        {
            if (balancedQuotas.All(x => x.QuotaName != quotaGroup.Key)) continue;
            
            var quotaCellsInGroup = quotaGroup.ToList();

            var query = $@"SELECT quotaid as CellId, balancing_priority as BalancingPriority 
                            FROM [{schemaName}].[quota_{quotaCellsInGroup.First().QuotaId}] WHERE quotaid IN @Ids";

            var cellsWithinOneQuota = await connection.QueryAsync<(int CellId, int BalancingPriority)>(
                query,
                new { Ids = quotaCellsInGroup.Select(x => x.CellId) }
            );
            result.Add(quotaGroup.Key, cellsWithinOneQuota.ToList().AsReadOnly());
        }

        return result;
    }
    
    private async Task<BvSurveyQuota> GetQuotaEntity(string projectId, string schema, int surveyId, DbDataReader row)
    {
        var quotaId = (int)row["quotaid"];
        var bvSurveyQuota = new BvSurveyQuota
        {
            SurveyId = surveyId,
            QuotaId = quotaId,
            Name = (string)row["quotaname"],
            TableName = (string)row["tablename"],
            Email = (string)row["email"],
            // iscati = 0 -> No quota in cati at all
            // iscati = 1 -> IsFCD = 1
            // iscati = 2 -> IsFCD = 0
            IsFcd = (int)row["iscati"] == 1 ? 1 : 0,
            IsOptimistic = (bool)row["is_optimistic"]
        };
        
        await row.CloseAsync();
        bvSurveyQuota.Data = new QuotaData
        {
            FieldNames = await TryGetQuotaFieldsById(projectId, schema, quotaId)
        };
        
        return bvSurveyQuota;
    }
    
    private BvSurveyQuotaCell GetQuotaCellEntity(DbDataReader row, int surveyId, int quotaId, List<string> fieldNames)
    {
        return new BvSurveyQuotaCell
        {
            SurveyId = surveyId,
            QuotaId = quotaId,
            CellId = (int)row["quotaid"],
            Counter = (int)row["counter"],
            Limit = (int)row["limit"],
            LiveCounter = (int)row["live_counter"],
            LiveLimit = (int)row["live_limit"],
            IsDisabled = (bool)row["disabled"],
            Data = new QuotaCellData
            {
                FieldValues = fieldNames.Select(fieldName => new QuotaCellFieldValue
                {
                    Field = fieldName, Value = (string)row[fieldName]
                }).ToArray()
            },
            IsOpen = false
        };
    }
    
    private async Task<string[]> TryGetQuotaFieldsById(string projectId, string schema, int quotaId)
    {
        string query = @$"SELECT [fieldname] 
                FROM {schema}.[quota_field]
                WHERE [quotaid] = @QuotaId";
        
        await using var sqlConnection = _sqlConnectionProvider.GetSurveyConnection(projectId);
        return (await sqlConnection.QueryAsync<string>(query, new { QuotaId = quotaId })).ToArray();
    }

    private async Task<string> GetQuotaTableName(string projectId, int quotaId)
    {
        var schema = _sqlConnectionProvider.GetSchema(projectId);
        string queryTableName = $@"SELECT [tablename]
                    FROM {schema}.[quotas]
                    WHERE [quotaid] = @QuotaId AND iscati > 0";
        
        await using var sqlConnection = _sqlConnectionProvider.GetSurveyConnection(projectId);
        return await sqlConnection.QueryFirstOrDefaultAsync<string>(queryTableName, new { QuotaId = quotaId });
    }
}