using System.Collections.Generic;
using System.Linq;
using Confirmit.Cati.Agent.Domain.Models;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Confirmit.Cati.Agent.Domain.DataAccess.Database;

public class GetMaxAndMinFilledCellsQueries
{
    private const string QueryTableNameFormat = "select tablename from <Schema>.quotas where quotaid = @quotaid";
    private const string QueryIsColumnExistsFormat = @"exec sp_executesql N'
SELECT COUNT(*) FROM sys.columns WHERE name = @columnName AND object_id = OBJECT_ID(@tableName)',
N'@tableName NVARCHAR(MAX), @columnName NVARCHAR(MAX)', @tableName = @tableName, @columnName = @columnName";

    private const string QueryGetMaxAndMinFilledCellsFormat =
@"exec sp_executesql N'
WITH priorityWeight(priority, weight) AS
(
    SELECT 0, 0.66f
    UNION 
    SELECT 1, 0.66f
    UNION 
    SELECT 2, 1.0f
    UNION 
    SELECT 3, 1.5f
),
cellData AS 
(   
    SELECT quotaId cellid,
           {1} as priority,
           counter as counter,
           limit * p.weight as limit
    FROM <Schema>.{0} q INNER JOIN priorityWeight p 
        ON {1} = p.priority
),
cellInfo AS
(
   SELECT	cellid, 
            priority,
			limit, 
			CASE WHEN limit = 0 OR limit <= counter THEN 100.00 
				ELSE (CAST(counter AS FLOAT)/CAST(limit AS FLOAT))*100.00 
			END filling
   FROM cellData
),
cellDisbalance AS
(
SELECT cellid, MAX(filling) OVER() - filling disbalance, limit, priority
FROM cellInfo
)
select top(@count) CellId, Priority, disbalance, CAST( limit * @threshold / 100.00 AS FLOAT) CallsCountNeededToComplete
from cellDisbalance
where disbalance >= @threshold and priority <> 0
order by priority DESC, checksum(NewID())
', N'@count INT, @threshold INT', @count = @count, @threshold = @threshold
";

    private string GetTableName(SqlConnection connection, int quotaId, string schema)
    {
        return connection.ExecuteScalar<string>(
            QueryTableNameFormat.Replace("<Schema>", schema),
            new { quotaid = quotaId });
    }

    private bool IsColumnExists(SqlConnection connection, string tableName, string columnName, string schema)
    {
        return connection.ExecuteScalar<int>(
            QueryIsColumnExistsFormat,
            new { tableName = schema + "." + tableName, columnName }) > 0;
    }

    public IEnumerable<PromotedCellEntity> ExecuteEntityList(int quotaId, string quotaName, SurveyConnectionInfo surveyConnectionInfo, int count, float processedCallsCountPerCompletedCall, int threshold)
    {
        var connection = surveyConnectionInfo.Connection;

        var schema = surveyConnectionInfo.SchemaName;
        string tableName = GetTableName(connection, quotaId, schema);

        bool isPriorityColumnExists = IsColumnExists(connection, tableName, "balancing_priority", schema);

        var promotedCells = connection.Query<PromotedCellEntity>(
        string.Format(
                QueryGetMaxAndMinFilledCellsFormat.Replace("<Schema>", schema),
                tableName,
                isPriorityColumnExists ? "q.balancing_priority" : "2"),
        new { count, threshold }).ToList();

        return promotedCells.Select(
            x => new PromotedCellEntity
            {
                QuotaId = quotaId,
                QuotaName = quotaName,
                CellId = x.CellId,
                Priority = x.Priority,
                CallsCountNeededToPromote = x.CallsCountNeededToComplete * processedCallsCountPerCompletedCall
            });
    }
}