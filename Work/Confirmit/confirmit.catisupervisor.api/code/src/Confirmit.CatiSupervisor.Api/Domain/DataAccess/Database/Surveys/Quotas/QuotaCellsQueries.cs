using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.TableType;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.NetCore.Cati.Framework.Common;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys.Quotas;

public class QuotaCellsQueries
{
    private readonly CatiDatabaseContext _databaseContext;
    private readonly ISqlConnectionProvider _sqlConnectionProvider;
    private readonly BulkCopy _bulkCopy;

    public QuotaCellsQueries(CatiDatabaseContext databaseContext, BulkCopy bulkCopy, ISqlConnectionProvider sqlConnectionProvider)
    {
        _databaseContext = databaseContext;
        _bulkCopy = bulkCopy;
        _sqlConnectionProvider = sqlConnectionProvider;
    }

    public async Task<BvSurveyQuotaCell> TryGetCellById(int companyId, int surveyId, int quotaId, int cellId)
    {
        var query = "SELECT * FROM [BvSurveyQuotaCell] WHERE [SurveyId] = @surveyId AND [QuotaId] = @quotaId AND [CellId] = @cellId";
        await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        return await connection.QuerySingleOrDefaultAsync<BvSurveyQuotaCell>(query, new { surveyId, quotaId, cellId });
    }
    
    public async Task<List<BvSurveyQuotaCell>> GetCells(
        int surveyId, int quotaId, SqlConnection openedConnection, SqlTransaction transaction)
    {
        var query = "SELECT * FROM [BvSurveyQuotaCell] WHERE [SurveyId] = @surveyId AND [QuotaId] = @quotaId";
        return (await openedConnection.QueryAsync<BvSurveyQuotaCell>(query, new { surveyId, quotaId }, transaction)).ToList();
    }

    public IQueryable<QuotaCellWithAggregatedData> GetQuotaCellsWithAggregatedData(int surveyId, bool withCallData, DateTime? startDayInDefaultTimezone)
    {
        return _databaseContext.QuotaCellWithAggregatedData.FromSqlRaw($@"
            SELECT
                CONCAT(quota.QuotaId, '_', cell.CellID) AS Id,
                cell.CellID AS CellId,
                CASE WHEN cell.Counter > 0 THEN cell.Counter ELSE 0 END AS Counter, 
                cell.Limit, 
                (cell.Limit - cell.Counter) AS Remaining,
                CASE 
                    WHEN cell.Limit > cell.Counter AND cell.Limit > 0 THEN 
                        Convert(Int,Round(((CASE WHEN cell.Counter > 0 THEN cell.Counter ELSE 0 END) * 100.0 / cell.Limit), 0)) 
                    ELSE 100 
                END AS CounterPercentage,
                (
                    SELECT 
                        STRING_AGG(FieldValues.x.value('Field[1]', 'NVARCHAR(MAX)') + '=' + FieldValues.x.value('Value[1]', 'NVARCHAR(MAX)'), '; ')
                    FROM 
                        cell.XmlData.nodes('/QuotaCellData/FieldValues/QuotaCellFieldValue') AS FieldValues(x)
                ) AS Criteria,
                CASE WHEN quota.IsOptimistic = 1 THEN cell.LiveLimit ELSE NULL END AS OptimisticTotalLimit,
                CASE WHEN quota.IsOptimistic = 1 THEN cell.LiveCounter ELSE NULL END AS InProgress,
                quota.QuotaId,
                cell.IsDisabled,
                CAST(quota.IsFCD AS BIT) AS IsFCD,
                {(startDayInDefaultTimezone != null ? $@"
        CASE WHEN quota.IsFCD = 1 
            THEN (
                SELECT COUNT(*) 
                FROM BvInterviewQuotaCell qc
                INNER JOIN BvHistory h ON [h].[InterviewId] = [qc].[InterviewId] AND [h].[SurveyId] = [qc].[SurveyID] 
                WHERE cell.CellID = qc.CellID 
                    AND [qc].[QuotaID] = quota.QuotaId 
                    AND [h].[SurveyId] = @SurveyId 
                    AND h.Its = {(int)CallOutcome.Completed} 
                    AND h.firedTime BETWEEN @StartDate AND @EndDate) 
            ELSE NULL 
            END AS DailyAchievedCount, " : "NULL AS DailyAchievedCount, ")}
                quota.Name AS QuotaName,{(withCallData ? @"
                CASE WHEN quota.IsFCD = 1 THEN ISNULL(CallsData.EnabledCalls, 0) ELSE NULL END AS EnabledCalls,
                CASE WHEN quota.IsFCD = 1 THEN ISNULL(CallsData.ScheduledCalls, 0) ELSE NULL END AS ScheduledCalls" : "NULL AS EnabledCalls, NULL AS ScheduledCalls")}
            FROM BvSurveyQuotaCell AS cell
            LEFT JOIN BvSurveyQuota AS quota ON cell.SurveyId = quota.SurveyId AND cell.QuotaId = quota.QuotaId
            {(withCallData ? $@"LEFT JOIN
			(
				SELECT SurveyId, QuotaId, CellId, [{(int)CallState.Scheduled}] AS EnabledCalls, ([{(int)CallState.DisabledByFCD}] + [{(int)CallState.Scheduled}] + [{(int)CallState.DisabledByUser}]) AS ScheduledCalls FROM (
				SELECT 
					call.CallState, iquotacell.QuotaId, iquotacell.CellId, iquotacell.SurveyID
				FROM BvInterviewQuotaCell AS iquotacell 
				INNER JOIN BvSvySchedule AS call 
					ON call.SurveySid = iquotacell.SurveyId AND call.InterviewId = iquotacell.Interviewid AND call.CallState > 0
				) AS SourceTable
				PIVOT(
					COUNT(CallState) FOR CallState IN ([{(int)CallState.DisabledByFCD}], [{(int)CallState.Scheduled}], [{(int)CallState.DisabledByUser}])
				) AS PivotTable 
			) AS CallsData ON CallsData.SurveyID = cell.SurveyID AND CallsData.QuotaID = cell.QuotaID AND cell.CellID = CallsData.CellID" : "")}
            WHERE 
                cell.SurveyId = @SurveyId AND 
                cell.CellID > 0
        ", new SqlParameter("SurveyId", surveyId), new SqlParameter("StartDate", startDayInDefaultTimezone ?? DateTime.UtcNow), new SqlParameter("EndDate", startDayInDefaultTimezone?.AddDays(1) ?? DateTime.UtcNow));
    }
    
    public async Task MergeCellsCountersData(int companyId, IEnumerable<BvSurveyQuotaCell> cells)
    {
        var updateCellsQuery = @"
            MERGE 
                [BvSurveyQuotaCell] AS TARGET
                USING @temp AS SOURCE
            ON
                (TARGET.[SurveyID] = SOURCE.[SurveyID] AND TARGET.[QuotaID] = SOURCE.[QuotaID] AND TARGET.[CellID] = SOURCE.[CellID])
            WHEN MATCHED THEN UPDATE SET 
                TARGET.[Counter] = SOURCE.[Counter], 
                TARGET.[Limit] = SOURCE.[Limit],
                TARGET.[LiveCounter] = SOURCE.[LiveCounter], 
                TARGET.[LiveLimit] = SOURCE.[LiveLimit],
                TARGET.[IsDisabled] = SOURCE.[IsDisabled];";
        
        var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        await conn.QueryAsync(updateCellsQuery, new { temp = BvSurveyQuotaCellTypeAdapter.CreateQueryParameter(cells) });
    }

    public async Task MergeCells(IEnumerable<BvSurveyQuotaCell> cellsToUpdate, SqlConnection connection, SqlTransaction transaction)
    {
        var updateCellsQuery = @"
            MERGE 
                [BvSurveyQuotaCell] AS TARGET
                USING @temp AS SOURCE
            ON
                (TARGET.[SurveyID] = SOURCE.[SurveyID] AND TARGET.[QuotaID] = SOURCE.[QuotaID] AND TARGET.[CellID] = SOURCE.[CellID])
            WHEN MATCHED THEN UPDATE SET 
                TARGET.[Counter] = SOURCE.[Counter], 
                TARGET.[Limit] = SOURCE.[Limit],
                TARGET.[LiveCounter] = SOURCE.[LiveCounter], 
                TARGET.[LiveLimit] = SOURCE.[LiveLimit],
                TARGET.[IsDisabled] = SOURCE.[IsDisabled], 
                TARGET.[IsOpen] = SOURCE.[IsOpen], 
                TARGET.[XmlData] = SOURCE.[XmlData]
            WHEN NOT MATCHED BY TARGET THEN INSERT VALUES 
            (
                SOURCE.[SurveyID], SOURCE.[QuotaID], SOURCE.[CellID], 
                SOURCE.[Counter], SOURCE.[Limit], SOURCE.[LiveCounter], 
                SOURCE.[LiveLimit], SOURCE.[IsDisabled], SOURCE.[IsOpen], SOURCE.[XmlData]
            );";

        await connection.QueryAsync(updateCellsQuery, new { temp = BvSurveyQuotaCellTypeAdapter.CreateQueryParameter(cellsToUpdate) }, transaction);
    }

    public async Task MergeCell(BvSurveyQuotaCell entity, SqlConnection connection, SqlTransaction transaction)
    {
        string mergeSql = @"
            MERGE dbo.[BvSurveyQuotaCell] AS target
            USING
            (
                VALUES
                (
                    @SurveyId,
                    @QuotaId,
                    @CellId,
                    @Counter,
                    @Limit,
                    @LiveCounter,
                    @LiveLimit,
                    @IsDisabled,
                    @IsOpen,
                    @XmlData
                )
            ) AS source
            (
                SurveyID,
                QuotaID,
                CellID,
                Counter,
                Limit,
                LiveCounter,
                LiveLimit,
                IsDisabled,
                IsOpen,
                XmlData
            )
            ON
            (
                target.[SurveyID] = source.[SurveyID] AND
                target.[QuotaID] = source.[QuotaID] AND
                target.[CellID] = source.[CellID]
            )
            WHEN MATCHED THEN UPDATE SET
                target.[Counter] = source.[Counter],
                target.[Limit] = source.[Limit],
                target.[LiveCounter] = source.[LiveCounter],
                target.[LiveLimit] = source.[LiveLimit],
                target.[IsDisabled] = source.[IsDisabled],
                target.[IsOpen] = source.[IsOpen],
                target.[XmlData] = source.[XmlData]
            WHEN NOT MATCHED BY TARGET THEN INSERT
            (
                [SurveyID],
                [QuotaID],
                [CellID],
                [Counter],
                [Limit],
                [LiveCounter],
                [LiveLimit],
                [IsDisabled],
                [IsOpen],
                [XmlData]
            )
            VALUES
            (
                SurveyID,
                QuotaID,
                CellID,
                Counter,
                Limit,
                LiveCounter,
                LiveLimit,
                IsDisabled,
                IsOpen,
                XmlData
            );";

        await connection.QueryAsync(mergeSql, new {
            entity.SurveyId, entity.QuotaId, entity.CellId, entity.Counter, entity.Limit, entity.LiveCounter,
            entity.LiveLimit, entity.IsDisabled, IsOpen = entity.IsOpen, entity.XmlData
        }, transaction);
    }

    public async Task UpdateCellsState(int surveyId, int quotaId, List<int> cellIds, bool isOpen, SqlConnection connection, SqlTransaction transaction)
    {
        if (cellIds.Count == 0)
        {
            return;
        }

        var updateCellsQuery =
            @"UPDATE [BvSurveyQuotaCell] 
              SET [IsOpen] = @IsOpen 
              WHERE [SurveyID] = @SurveyId AND [QuotaID] = @QuotaId AND EXISTS( SELECT 1 FROM @Ids where Value = [CellID] )";

        await connection.QueryAsync(updateCellsQuery,
            new { SurveyId = surveyId, QuotaId = quotaId, IsOpen = isOpen, Ids = BvIntArrayTypeAdapter.CreateQueryParameter(cellIds) }, transaction);
    }

    public async Task DeleteCellsByIds(int surveyId, int quotaId, List<int> cellIdsForDeletion, SqlConnection connection, SqlTransaction transaction)
    {
        var deleteCellsQuery = $"DELETE FROM [BvSurveyQuotaCell] WHERE [SurveyId] = @SurveyId AND [QuotaId] = @QuotaId AND [CellID] in ({string.Join(", ", cellIdsForDeletion)})";
        await connection.QueryAsync(deleteCellsQuery, new
            { SurveyId = surveyId, QuotaId = quotaId }, transaction);
    }

    public async Task DeleteCellsByQuotaIds(int surveyId, IEnumerable<int> quotaIds, SqlConnection connection, DbTransaction transaction)
    {
        if (quotaIds == null) return;

        var quotaIdsForDeletion = string.Join(", ", quotaIds);
        if (string.IsNullOrWhiteSpace(quotaIdsForDeletion)) return;

        var deleteSql =
            $"DELETE FROM [BvSurveyQuotaCell] WHERE [SurveyId] = @surveyId AND [QuotaId] in ({quotaIdsForDeletion})";
        await connection.QueryAsync(deleteSql, new { surveyId }, transaction);
    }

    public async Task InsertCells(List<BvSurveyQuotaCell> cells, SqlConnection connection, SqlTransaction transaction)
    {
        var bulkTable = CreateCellDataTable();
        foreach (var cell in cells)
        {
            SaveEntity2CellDataTable(bulkTable, cell);
        }

        await _bulkCopy.Copy(connection, bulkTable, transaction);
    }

    private DataTable CreateCellDataTable()
    {
        var table = new DataTable("BvSurveyQuotaCell");
        var columnSurveyID = new DataColumn("SurveyID", typeof(int));
        columnSurveyID.AllowDBNull = false;
        table.Columns.Add(columnSurveyID);

        var columnQuotaID = new DataColumn("QuotaID", typeof(int));
        columnQuotaID.AllowDBNull = false;
        table.Columns.Add(columnQuotaID);

        var columnCellID = new DataColumn("CellID", typeof(int));
        columnCellID.AllowDBNull = false;
        table.Columns.Add(columnCellID);

        var columnCounter = new DataColumn("Counter", typeof(int));
        columnCounter.AllowDBNull = false;
        table.Columns.Add(columnCounter);

        var columnLimit = new DataColumn("Limit", typeof(int));
        columnLimit.AllowDBNull = false;
        table.Columns.Add(columnLimit);

        var columnLiveCounter = new DataColumn("LiveCounter", typeof(int));
        columnLiveCounter.AllowDBNull = false;
        table.Columns.Add(columnLiveCounter);

        var columnLiveLimit = new DataColumn("LiveLimit", typeof(int));
        columnLiveLimit.AllowDBNull = false;
        table.Columns.Add(columnLiveLimit);

        var columnIsDisabled = new DataColumn("IsDisabled", typeof(bool));
        columnIsDisabled.AllowDBNull = false;
        table.Columns.Add(columnIsDisabled);

        var columnIsOpen = new DataColumn("IsOpen", typeof(bool));
        columnIsOpen.AllowDBNull = false;
        table.Columns.Add(columnIsOpen);

        var columnXmlData = new DataColumn("XmlData", typeof(string));
        columnXmlData.AllowDBNull = true;
        table.Columns.Add(columnXmlData);

        return table;
    }

    private void SaveEntity2CellDataTable(DataTable table, BvSurveyQuotaCell entity)
    {
        var rowData = new object[] {
            entity.SurveyId,
            entity.QuotaId,
            entity.CellId,
            entity.Counter,
            entity.Limit,
            entity.LiveCounter,
            entity.LiveLimit,
            entity.IsDisabled,
            entity.IsOpen,
            entity.XmlData
        };

        table.Rows.Add(rowData);
    }
}