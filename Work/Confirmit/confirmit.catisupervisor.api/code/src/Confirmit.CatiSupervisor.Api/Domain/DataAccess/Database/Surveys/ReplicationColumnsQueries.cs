using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;

public class ReplicationColumnsQueries
{
    private readonly CatiDatabaseContext _catiDatabaseContext;
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public ReplicationColumnsQueries(ISqlConnectionProvider sqlConnectionProvider, CatiDatabaseContext catiDatabaseContext)
    {
        _catiDatabaseContext = catiDatabaseContext;
        _sqlConnectionProvider = sqlConnectionProvider;
    }

    public async Task<List<BvReplicationColumns>> GetBySurveyId(int surveyId)
    {
        var result = await (
            from rt in _catiDatabaseContext.BvReplicationTables.AsQueryable()
            join rc in _catiDatabaseContext.BvReplicationColumns
                on rt.Id equals rc.TableId
            where rt.SurveySid == surveyId
            select rc).ToListAsync();

        return result;
    }
    
    public async Task<bool> DoesColumnExist(int companyId, int surveySid, string columnName)
    {
        var query = @"SELECT COUNT(*) 
            FROM [BvReplicationTables] rt 
            LEFT JOIN [BvReplicationColumns] rc ON rc.[TableID] = rt.[ID] 
            WHERE rt.[SurveySid] = @SurveySID AND rc.[ColumnName] = @ColumnName";

        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        var result = await connection.QuerySingleOrDefaultAsync<int>(query,
            new {
                SurveySID = surveySid,
                ColumnName = columnName,
            });

        return result > 0;
    }

    public async Task ChangeOrderOfIndexColumns(int companyId, int surveySid, int quotaId, string[] firstIndexColumns)
    {
        var tableName = GetDestinationTableName(surveySid);
        var indexName = GetQuotaIndexName(quotaId);

        var indexFields = await GetIndexFields(companyId, tableName, quotaId);
        var firstIndexColumnsOrdered = firstIndexColumns.OrderBy(x => x);
        var indexFieldsOrdered = indexFields.Where(x => !x.IsIncluded).Take(firstIndexColumns.Length).Select(x => x.Name).OrderBy(x => x);

        if (firstIndexColumnsOrdered.SequenceEqual(indexFieldsOrdered))
        {
            return;
        }

        using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
        {
            await DeleteNonClusteredIndex(companyId, tableName, indexName);

            await CreateNonClusteredIndex(companyId, new ReplicationSchemaIndex()
            {
                TableName = tableName,
                Name = GetQuotaIndexName(quotaId),
                IndexedColumnNames = firstIndexColumns.Union(indexFields.Where(x => !x.IsIncluded).Select(x => x.Name)).ToArray(),
                IncludedColumnNames = indexFields.Where(x => x.IsIncluded).Select(x => x.Name).ToArray()
            });

            if (firstIndexColumns[0] != indexFields.First().Name)
            {
                var indexExist = await CheckIfNonClusteredIndexExists(companyId, tableName, GetColumnIndexName(indexFields.First().Name));

                if (!indexExist)
                {
                    await CreateNonClusteredIndex(companyId, new ReplicationSchemaIndex()
                    {
                        TableName = tableName,
                        Name = GetColumnIndexName(indexFields.First().Name),
                        IndexedColumnNames = new[] { indexFields.First().Name }
                    });
                }
                await DeleteNonClusteredIndex(companyId, tableName, GetColumnIndexName(firstIndexColumns[0]));
            }
            transaction.Complete();
        }
    }

    public async Task<IReadOnlyCollection<IndexedColumnInfo>> GetIndexFields(int companyId, string tableName, int quotaId)
    {
        var indexName = GetQuotaIndexName(quotaId);

        var query = $@"
                    SELECT c.name, CASE WHEN key_ordinal > 0 THEN 'False' ELSE 'True' END as IsIncluded
                    FROM sys.index_columns ic
                    INNER JOIN sys.columns c ON c.object_id = ic.object_id and c.column_id = ic.column_id
                    INNER JOIN sys.indexes i ON ic.index_id = i.index_id AND ic.object_id = i.object_id AND i.name= @IndexName
                    WHERE ic.object_id = object_id('[dbo].[' + @TableName + ']')
                    ORDER BY index_column_id
                    ";
        using (var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            var result = await conn.QueryAsync<IndexedColumnInfo>(query, new { IndexName = indexName, TableName = tableName });
            return result.ToList();
        }
    }

    private async Task<bool> CheckIfNonClusteredIndexExists(int companyId, string tableName, string indexName)
    {
        using (var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            var query = $"SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('[dbo].[{tableName}]') AND is_primary_key = 0 AND type_desc = 'NONCLUSTERED' AND name = '{indexName}'";
            var result = await conn.ExecuteScalarAsync<int?>(query);
            return result.HasValue && result.Value == 1;
        }
    }

    private async Task DeleteNonClusteredIndex(int companyId, string tableName, string indexName)
    {
        using (var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            var query = $"DROP INDEX IF EXISTS [{indexName}] ON [dbo].[{tableName}]";
            await conn.ExecuteAsync(query);
        }
    }

    public string GetColumnIndexName(string columnName)
    {
        return $"IX_repl_{columnName}";
    }

    public string GetQuotaIndexName(int quotaId)
    {
        return $"IX_Quota{quotaId}";
    }

    public string GetDestinationTableName(int surveySid)
    {
        return $"BvReplicatedData_{surveySid}";
    }

    public async Task CreateNonClusteredIndex(int companyId, ReplicationSchemaIndex rsIndex)
    {
        var keyColumns = new StringBuilder("(");
        foreach (var columnName in rsIndex.IndexedColumnNames)
        {
            keyColumns.Append($"[{columnName}],");
        }

        keyColumns.Append(")");

        var includedColumns = new StringBuilder();
        foreach (var columnName in rsIndex.IncludedColumnNames)
        {
            includedColumns.Append($"[{columnName}],");
        }

        var includedColumnsStr = string.Empty;
        if (includedColumns.Length > 0)
        {
            includedColumnsStr = $"INCLUDE ({includedColumns.ToString().TrimEnd(',')})";
        }

        using (var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
        {
            var query = $"CREATE NONCLUSTERED INDEX [{rsIndex.Name}] ON [dbo].[{rsIndex.TableName}] {keyColumns.ToString().Replace(",)", ")")} {includedColumnsStr}";
            await conn.ExecuteAsync(query);
        }
    }

    public class ReplicationSchemaIndex
    {
        public string TableName;
        public string Name;
        public string[] IndexedColumnNames;
        public string[] IncludedColumnNames = { };
    }

    public class IndexedColumnInfo
    {
        public string Name { get; set; }
        public bool IsIncluded { get; set; }
        public IndexedColumnInfo() { }
        public IndexedColumnInfo(string name, bool isIncluded)
        {
            Name = name;
            IsIncluded = isIncluded;
        }
    }
}