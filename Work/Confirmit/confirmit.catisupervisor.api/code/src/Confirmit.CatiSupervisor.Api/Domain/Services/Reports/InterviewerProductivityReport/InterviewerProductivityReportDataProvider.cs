using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.NetCore.Cati.Framework.Common;
using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DialType = Confirmit.CatiSupervisor.Api.Common.Enums.DialType;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports;

public class InterviewerProductivityReportDataProvider
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;
    private readonly ToggleSettingsProvider _toggleSettings;
    private readonly IExtendedStatusesGroupQueries _extendedStatusesGroupQueries;
    private readonly IExtendedStatusesQueries _extendedStatusesQueries;
    private readonly InterviewerProductivityReportColumnInfoProvider _columnInfoProvider;

    public InterviewerProductivityReportDataProvider(
        ISqlConnectionProvider sqlConnectionProvider, ToggleSettingsProvider toggleSettings,
        IExtendedStatusesGroupQueries extendedStatusesGroupQueries,
        IExtendedStatusesQueries extendedStatusesQueries,
        InterviewerProductivityReportColumnInfoProvider columnInfoProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
        _toggleSettings = toggleSettings;
        _extendedStatusesGroupQueries = extendedStatusesGroupQueries;
        _extendedStatusesQueries = extendedStatusesQueries;
        _columnInfoProvider = columnInfoProvider;
    }

    public async Task<DataTable> GetData(BvInterviewerProductivityReportParameters parameters)
    {
        var sql = await GetReportSqlQuery(parameters);
        using var conn = _sqlConnectionProvider.GetReadonlyConnectionForSpecificCompany(parameters.CompanyId);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddRange(GetSqlParameters(parameters));

        var reportData = new DataTable();
        new SqlDataAdapter(cmd).Fill(reportData);

        var allSurveysSelected = parameters.SurveyIds == null || !parameters.SurveyIds.Any();
        if (allSurveysSelected)
        {
            var ids = reportData.Select().Select(x => (int)x["PersonId"]).ToArray();
            var logonData = GetLogOnData(parameters.CompanyId, parameters.StartTime, parameters.EndTime, ids, parameters.DialTypeIds);
            reportData.PrimaryKey = new System.Data.DataColumn[] { reportData.Columns["PersonId"] };
            logonData.PrimaryKey = new System.Data.DataColumn[] { logonData.Columns["PersonId"] };
            reportData.Merge(logonData, false);

            reportData.PrimaryKey = null;
            reportData.Columns["PersonId"].Unique = false;
        }

        return reportData;
    }

    private SqlParameter[] GetSqlParameters(BvInterviewerProductivityReportParameters parameters)
    {
        var allSurveysSelected = parameters.SurveyIds == null || !parameters.SurveyIds.Any();
        return new SqlParameter[] {
            CreateSqlParameter("UserName", SqlDbType.NVarChar, parameters.UserName),
            CreateSqlParameter("SurveySids", SqlDbType.NVarChar, StringService.Join(parameters.SurveyIds)),
            CreateSqlParameter("PersonSids", SqlDbType.NVarChar, StringService.Join(parameters.InterviewerIds)),
            CreateSqlParameter("UseDialer", SqlDbType.Bit, parameters.ShowDialerAttempts),
            CreateSqlParameter("HideEmpty", SqlDbType.Bit, !parameters.IncludeZeroValues),
            CreateSqlParameter("CalcAllBreakHistory", SqlDbType.Bit, allSurveysSelected),
            CreateSqlParameter("StartDate", SqlDbType.DateTime, parameters.StartTime ?? SqlDateTime.MinValue),
            CreateSqlParameter("EndDate", SqlDbType.DateTime, parameters.EndTime ?? SqlDateTime.MaxValue),
            CreateSqlParameter("SurveyDataFilter", SqlDbType.NVarChar, parameters.SurveyDataFilter),
            CreateSqlParameter("StartShift", SqlDbType.DateTime, parameters.ShiftStartTime),
            CreateSqlParameter("EndShift", SqlDbType.DateTime, parameters.ShiftEndTime),
            CreateSqlParameter("IncludeOpenEndReviewTimeInInterviewDuration", SqlDbType.Bit, _toggleSettings.IncludeOpenEndReviewTimeInInterviewDuration),
            CreateSqlParameter("CallCenterIds", SqlDbType.NVarChar, StringService.Join(parameters.CallCenterIds))
        };
    }

    private async Task<string> GetReportSqlQuery(BvInterviewerProductivityReportParameters parameters)
    {
        var itsTable = await GetItsTable(parameters.TemplateColumns);
        var createItsTableSqlPart = GetCreateItsTableQuery(itsTable);
        var selectItsSqlPath = GetSelectItsDataQuery(itsTable);
        var filterByDialTypeIdCondition = GetFilterByDialTypeIdCondition(parameters.DialTypeIds);
        return $@"
 DECLARE @DiallerName NVARCHAR(20)
 SET  @DiallerName = N'Dialer';

 CREATE TABLE #Persons(
     PersonSid int primary key, 
     Name NVARCHAR (255), 
     FullName NVARCHAR (255),
     Attribute1 NVARCHAR (50),
     Attribute2 NVARCHAR (50),
     Attribute3 NVARCHAR (50),
     Attribute4 NVARCHAR (50),
     Attribute5 NVARCHAR (50),  
     DurationPaid int, 
     DurationUnpaid int)
 INSERT INTO #Persons
 SELECT p.SID AS PersonSid,
        p.Name AS Name,
        p.FullName AS FullName,
        p.Attribute1 AS Attribute1,
        p.Attribute2 AS Attribute2,
        p.Attribute3 AS Attribute3,
        p.Attribute4 AS Attribute4,
        p.Attribute5 AS Attribute5,
		NULL,
		NULL
 FROM dbo.utilSplitNumbers( ISNULL(@PersonSids, ''), ',') s
 INNER JOIN BvPerson p ON p.SID = s.Item
 INNER JOIN dbo.utilSplitNumbers(@CallCenterIds, ',') cc ON cc.Item = p.CallCenterID
 UNION 
 SELECT p.Sid AS PersonSid,
        p.Name AS Name,
        p.FullName AS FullName,
        p.Attribute1 AS Attribute1,
        p.Attribute2 AS Attribute2,
        p.Attribute3 AS Attribute3,
        p.Attribute4 AS Attribute4,
        p.Attribute5 AS Attribute5,        
		NULL,
		NULL
 FROM BvPerson p
 INNER JOIN dbo.utilSplitNumbers(@CallCenterIds, ',') cc ON cc.Item = p.CallCenterID
 WHERE @PersonSids IS NULL
 UNION
 SELECT DialerSid AS PersonSid,
        @DiallerName AS Name,
        @DiallerName AS FullName,
        NULL,
        NULL,
        NULL,
        NULL,
        NULL,
		NULL,
		NULL
 FROM (SELECT 0 AS DialerSid) AS dialerSids
 WHERE @UseDialer = 1

 CREATE TABLE #SurveyIdsList(SurveyId  int primary key)
 INSERT INTO #SurveyIdsList
 SELECT ids.Item AS SurveyId 
 FROM dbo.utilSplitNumbers( ISNULL(@SurveySids, ''), ',') AS ids
 UNION
 SELECT SID AS SurveyId 
 FROM BvSurvey AS survey
 LEFT JOIN BvUserSurveyPermission as permission 
    ON permission.SurveySID = survey.SID AND permission.UserName = @UserName
 WHERE survey.State <> 2 AND @SurveySids IS NULL 
 
 IF ( @CalcAllBreakHistory = 1 )
	INSERT INTO #SurveyIdsList VALUES(0)

DECLARE @StartShiftTime DATETIME = CAST(@StartShift AS DATETIME);
DECLARE @EndShiftTime DATETIME = CAST(@EndShift AS DATETIME);
DECLARE @diff TIME;
 
IF CAST(@StartShiftTime AS TIME) > CAST(@EndShiftTime AS TIME)
	select @diff = CAST('00:00:00' - (@StartShiftTime-@EndShiftTime) AS TIME )
else
	select @diff = CAST(@EndShiftTime-@StartShiftTime AS TIME)


 ;WITH TimeBreaksHistory AS
 (

     
    SELECT ISNULL(SUM(ISNULL(
	   	    	CASE WHEN CAST( '00:00:00' - (DATEADD ( SECOND, ISNULL(Duration,  DATEDIFF(SECOND, StartTime, GETUTCDATE())), StartTime ) - @EndShiftTime)  AS TIME )  < @diff
				THEN
					ISNULL(Duration,  DATEDIFF(SECOND, StartTime, GETUTCDATE()))
				ELSE
				     DATEDIFF(SECOND,  CAST(StartTime AS TIME), CAST ( @EndShiftTime AS TIME) )
			END, ISNULL(Duration,  DATEDIFF(SECOND, StartTime, GETUTCDATE())))
	), 0) Duration, 
	InterviewerId,
	ISNULL(bt.IsPaid, 1) as IsPaid
    FROM BvTimeBreaksHistory h
	LEFT JOIN #SurveyIdsList s
	ON h.SurveyId = s.SurveyId
	LEFT JOIN BvBreakType bt on bt.Id = h.BreakTypeId
    WHERE StartTime BETWEEN @StartDate AND @EndDate AND ( s.SurveyId IS NOT NULL )
	    AND (@StartShiftTime IS NULL OR CAST( StartTime - @StartShiftTime  AS TIME ) <= @diff) 
        AND (Duration IS NOT NULL OR DATEDIFF(HOUR, StartTime, GETUTCDATE()) < 12) --filter out possible old hanged breaks
    {filterByDialTypeIdCondition}
    GROUP BY InterviewerId, IsPaid
 ),
 AggregatedBreaksHistory AS (
	SELECT tbh.InterviewerId,
	DurationPaid = sum(CASE WHEN tbh.IsPaid = 1 THEN tbh.Duration ELSE 0 END),
	DurationUnpaid = sum(CASE WHEN tbh.IsPaid = 0 THEN tbh.Duration ELSE 0 END)
	FROM TimeBreaksHistory tbh
	GROUP BY tbh.InterviewerId
 )
 update #persons
 SET DurationPaid = AggregatedBreaksHistory.DurationPaid,
 DurationUnpaid = AggregatedBreaksHistory.DurationUnpaid
 FROM AggregatedBreaksHistory
 WHERE #persons.PersonSid = AggregatedBreaksHistory.InterviewerId

 CREATE TABLE #respids 
( 
	surveyid INT,
	respid int,
	PRIMARY KEY CLUSTERED 
	(
		[SurveyId] ASC,
		[respid] ASC
	)
)

IF (@SurveyDataFilter IS NOT NULL)
BEGIN
	DECLARE @sql NVARCHAR(MAX)
	SET @sql = N'INSERT INTO #respids SELECT ' +  @SurveySids + ', respid from [dbo].[BvReplicatedData_' + @SurveySids + '] AS CFInterview WHERE ' + @SurveyDataFilter 
	EXEC (@sql)
END

{createItsTableSqlPart}

;WITH FilteredHistory AS 
(
	SELECT 
	Duration,
	ConfirmitDuration,
	WaitingTime,
	OpenEndReviewDuration,
	IIF(@IncludeOpenEndReviewTimeInInterviewDuration = 0, ISNULL(OpenEndReviewDuration, 0), 0) as OpenEndReviewDurationForLogonTime,
    PreviewTime,
    ConnectedTime,
    WrapTime,
    PersonSid,
    FiredTime,
	RoleID,
	ITS,
	h.SurveyId,
	InterviewId
	FROM BvHistory h
	LEFT JOIN #respids i on i.respid = h.InterviewId AND i.surveyid = h.SurveyId
	WHERE (@StartShiftTime IS NULL OR CAST( firedTime - @StartShiftTime  AS TIME ) <= @diff) AND
	(i.respid IS NOT NULL OR @SurveyDataFilter IS NULL)
	{filterByDialTypeIdCondition}
)
 SELECT
  p.PersonSid AS PersonId,
  p.Name AS PersonName,
  p.FullName AS DisplayName,
  p.Attribute1 AS Attribute1,
  p.Attribute2 AS Attribute2,
  p.Attribute3 AS Attribute3,
  p.Attribute4 AS Attribute4,
  p.Attribute5 AS Attribute5,
  (ISNULL(SUM(ISNULL(h.Duration, h.ConfirmitDuration)), 0) + ISNULL(SUM(h.WaitingTime), 0) + ISNULL(p.DurationPaid, 0) +
  ISNULL(p.DurationUnpaid, 0)) + ISNULL(SUM(h.OpenEndReviewDurationForLogonTime), 0) AS LogOnTime,
  ISNULL(SUM(h.WaitingTime), 0) AS WaitingTime,
  ISNULL(p.DurationPaid, 0) AS OnBreakTimePaid,
  ISNULL(p.DurationUnpaid, 0) AS OnBreakTimeUnpaid,
  ISNULL(AVG(CASE WHEN itl.Completes > 0 THEN h.Duration ELSE NULL END), 0) AS AverageCompletedInterviewDuration,
  ISNULL(SUM(h.OpenEndReviewDuration), 0) AS OpenEndReviewDuration,
  ISNULL(SUM(h.PreviewTime), 0) AS PreviewDuration,
  ISNULL(SUM(h.WrapTime), 0) AS WrapDuration,
  ISNULL(SUM(h.ConnectedTime), 0) AS ConnectedDuration,
  ISNULL(SUM(ISNULL(h.Duration, h.ConfirmitDuration)), 0) AS InterviewDuration
{selectItsSqlPath}
 FROM #Persons p
 LEFT JOIN FilteredHistory h ON p.PersonSid = h.PersonSid AND
        h.FiredTime >= @StartDate AND
        h.FiredTime <= @EndDate AND
        h.RoleID = 2 AND --we should not calced calls which were added during sample addition
        h.SurveyId IN (SELECT sil.SurveyId FROM #SurveyIdsList sil)
 LEFT JOIN #ItsList itl ON itl.StateId = h.ITS

 GROUP BY p.PersonSid, p.Name, p.FullName, p.Attribute1, p.Attribute2, p.Attribute3, p.Attribute4, p.Attribute5, p.DurationPaid, p.DurationUnpaid
 HAVING (@HideEmpty = 0 OR (ISNULL(SUM(ISNULL(h.Duration, h.ConfirmitDuration)), 0) + ISNULL(SUM(h.WaitingTime), 0)) > 0 OR p.PersonSid = 0)
";
    }

    public async Task<IEnumerable<SurveyInfo>> GetActiveSurveys(BvInterviewerProductivityReportParameters parameters)
    {
        var filterByDialTypeIdCondition = GetFilterByDialTypeIdCondition(parameters.DialTypeIds);

        var sql = $@"
            DECLARE @DefaultStateGroupID INTEGER
            SELECT top(1) @DefaultStateGroupID = ID 
            FROM BvStateGroup 
            ORDER BY [Order] ASC;

            CREATE TABLE #surveys([SurveyId] int primary key, [ProjectId] nvarchar(255), [Description] nvarchar(255))
            INSERT INTO #surveys
            SELECT survey.SID AS SurveyId, survey.Name AS ProjectId, survey.Description  FROM BvSurvey AS survey
            LEFT JOIN dbo.utilSplitNumbers( ISNULL(@SurveySids, ''), ',') AS ids 
                ON ids.Item = survey.SID 
            LEFT JOIN BvUserSurveyPermission as permission 
                ON permission.SurveySID = survey.SID AND permission.UserName = @UserName
            WHERE survey.State <> 2 AND ((@SurveySids IS NULL AND permission.SurveySID IS NOT NULL) OR ids.Item Is NOT NULL)
                     
            CREATE TABLE #persons(sid int primary key)
            INSERT INTO #persons
            SELECT SID
            FROM BvPerson
            LEFT JOIN dbo.utilSplitNumbers(ISNULL(@PersonSIDs, ''), ',') p ON [SID] = p.[Item]
            INNER JOIN dbo.utilSplitNumbers(@CallCenterIds, ',') cc ON [CallCenterID] = cc.[Item]
            WHERE (@PersonSIDs IS NULL) OR p.[Item] IS NOT NULL
            UNION
            SELECT DialerSid AS PersonSid
            FROM (SELECT 0 AS DialerSid) dialerSids
            WHERE @UseDialer = 1

            DECLARE @StartShiftTime DATETIME = CAST(@StartShift AS DATETIME);
            DECLARE @EndShiftTime DATETIME = CAST(@EndShift AS DATETIME);
            DECLARE @diff TIME;

            IF CAST(@StartShiftTime AS TIME) > CAST(@EndShiftTime AS TIME)
	            SELECT @diff = CAST('00:00:00' - (@StartShiftTime - @EndShiftTime) AS TIME)
            ELSE
	            SELECT @diff = CAST(@EndShiftTime - @StartShiftTime AS TIME)


            ;WITH BvHistory_CTE AS
            (
               SELECT [history].SurveyId, [history].PersonSid, [history].firedTime
               FROM #surveys [survey] 
               INNER JOIN [BvHistory] [history] ON [survey].[SurveyId] = [history].[SurveyId]
               WHERE [history].[FiredTime] BETWEEN @StartDate AND @EndDate AND
                     [history].[RoleID] = 2 AND
		             (@StartShiftTime IS NULL OR CAST( firedTime - @StartShiftTime  AS TIME ) <= @diff)
                     {filterByDialTypeIdCondition}
            ),
            HistoryGroupedBySurvey AS
            (
            SELECT 
	             [history].[SurveyId] AS [SurveySID],
	             MAX([history].[firedTime]) AS LastInterviewTime
	             FROM #persons [person]
	             INNER JOIN BvHistory_CTE [history] ON [history].[PersonSID] = [person].[SID]
	             GROUP BY [history].[SurveyId]
             )
             SELECT 
	            s.[ProjectId] AS [ProjectId],
	            s.[Description] AS [Name]
             FROM HistoryGroupedBySurvey c
             JOIN #surveys s
	            ON c.SurveySID = s.SurveyId
             ORDER BY c.LastInterviewTime desc
        ";

        using var conn = _sqlConnectionProvider.GetReadonlyConnectionForSpecificCompany(parameters.CompanyId);
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddRange(GetSqlParameters(parameters));

        var reader = await cmd.ExecuteReaderAsync();

        var parser = reader.GetRowParser<SurveyInfo>();
        var surveyInfo = new List<SurveyInfo>();
        while (reader.Read())
        {
            surveyInfo.Add(parser(reader));
        }

        return surveyInfo;
    }

    private DataTable GetLogOnData(int companyId, DateTime? startDate, DateTime? endDate, int[] personIds, int[] dialTypeIds)
    {
        var parameters = new SqlParameter[] {
            CreateSqlParameter("CompanyId", SqlDbType.Int, companyId),
            CreateSqlParameter("StartDate", SqlDbType.DateTime, startDate ?? SqlDateTime.MinValue),
            CreateSqlParameter("EndDate", SqlDbType.DateTime, endDate ?? SqlDateTime.MaxValue),
            CreateSqlParameter("PersonIds", SqlDbType.NVarChar, StringService.Join(personIds))
        };

        var filterByDialTypeIdCondition = GetFilterByDialTypeIdCondition(dialTypeIds);

        var sql = $@"
                SELECT 
                    [InterviewerId] AS PersonId,
                    SUM(
                        DATEDIFF(
                            SECOND, 
                            IIF([LoginTime] >= @StartDate, [LoginTime], @StartDate), 
                            IIF(
                                ISNULL([LogoutTime], GETUTCDATE()) <= @EndDate, 
                                ISNULL([LogoutTime], GETUTCDATE()), 
                                @EndDate
                            )
                        )
                    ) AS LogOnTime
                FROM CatiInterviewerSessionHistory 
                INNER JOIN STRING_SPLIT(@personIds, ',') ON value = [InterviewerId]
                {filterByDialTypeIdCondition}
                WHERE 
                    (CompanyId = @CompanyId AND
                    LoginTime <= @EndDate AND 
                    ISNULL([LogoutTime], GETUTCDATE()) >= @StartDate) AND
                    ([LogoutTime] IS NOT NULL OR DATEDIFF(HOUR, LoginTime, GETUTCDATE()) < 12)
                    
                GROUP BY [InterviewerId]";

        using var conn = _sqlConnectionProvider.ConfirmlogConnection;
        conn.Open();
        using var cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddRange(parameters.ToArray());

        var dataTable = new DataTable();
        new SqlDataAdapter(cmd).Fill(dataTable);

        return dataTable;
    }


    private async Task<DataTable> GetItsTable(List<ProductivityReportTemplateColumn> columns)
    {
        var columnsWithStatuses = columns.Where(x => x is ProductivityReportTemplateColumnWithStatuses)
            .Cast<ProductivityReportTemplateColumnWithStatuses>()
            .ToList();

        if (!columnsWithStatuses.Any(x => x.StandardColumnName == "Completes"))
        {
            columnsWithStatuses.Add(new ProductivityReportTemplateColumnWithStatuses()
            {
                StandardColumnName = "Completes",
                ExtendedStatuses = new List<int>() { 13 },
                IsIncludeStatuses = true
            });
        }

        if (!columnsWithStatuses.Any(x => x.StandardColumnName == "DialingsCount"))
        {
            columnsWithStatuses.Add(new ProductivityReportTemplateColumnWithStatuses()
            {
                StandardColumnName = "DialingsCount",
                ExtendedStatuses = new List<int>() { },
                IsIncludeStatuses = false
            });
        }

        var stateGroup = await _extendedStatusesGroupQueries.GetDefaultGroupAsync();
        var defaultStateGroupId = stateGroup.Id;
        var states = await _extendedStatusesQueries.GetStatusesByGroupIdAsync(defaultStateGroupId);

        var itsTable = new DataTable("ItsList");
        itsTable.Columns.Add("StateId");
        for (int i = 0; i < columnsWithStatuses.Count; i++)
        {
            var columnName = _columnInfoProvider.GetColumnName(columnsWithStatuses[i]);
            itsTable.Columns.Add(columnName);
        }

        foreach (var state in states)
        {
            var stateId = state.StateId;

            var row = itsTable.NewRow();
            row[0] = stateId;
            for (int i = 0; i < columnsWithStatuses.Count; i++)
            {
                var columnsWithStatus = columnsWithStatuses[i];

                bool isContains = columnsWithStatus.ExtendedStatuses.Contains(stateId);
                if (columnsWithStatus.IsIncludeStatuses)
                    row[i + 1] = isContains ? 1 : 0;
                else
                    row[i + 1] = isContains ? 0 : 1;
            }

            itsTable.Rows.Add(row);
        }

        return itsTable;
    }

    private string GetCreateItsTableQuery(DataTable itsTable)
    {
        var columnDefinition = StringService.Join(",", "{0} int", itsTable.Columns.Cast<System.Data.DataColumn>().Select(x => x.ColumnName));
        var createTableSb = new StringBuilder($"create table #ItsList ({columnDefinition})");

        string columnsByComma = StringService.Join(",", "{0}", itsTable.Columns.Cast<System.Data.DataColumn>().Select(x => x.ColumnName));
        createTableSb.Append($"insert into #ItsList ({columnsByComma}) values ");

        foreach (DataRow row in itsTable.Rows)
        {
            createTableSb.Append($"({string.Join(",", row.ItemArray)}),");
        }

        return createTableSb.ToString().TrimEnd(',');
    }

    private string GetSelectItsDataQuery(DataTable itsTable)
    {
        var selectString = StringService.Join(
            ",",
            "ISNULL(SUM(itl.{0}), 0) as {0}",
            itsTable.Columns.Cast<System.Data.DataColumn>().Where(x => x.ColumnName != "StateId").Select(x => x.ColumnName));

        return "  ," + selectString;
    }

    private SqlParameter CreateSqlParameter(string name, SqlDbType dbType, object value)
    {
        var sqlParameter = new SqlParameter(name, dbType);
        sqlParameter.Value = value ?? DBNull.Value;
        return sqlParameter;
    }

    private static string GetFilterByDialTypeIdCondition(int[] dialTypeIds)
    {
        var input = dialTypeIds ?? Array.Empty<int>();

        if (input.Length == 0)
            return string.Empty;

        var validIds = input
            .Where(id => Enum.IsDefined(typeof(DialType), id))
            .Distinct()
            .ToList();

        if (validIds.Count == 1)
            return $"AND DialTypeId = {validIds[0]} ";

        var totalDialTypes = Enum.GetValues<DialType>().Length;

        if (validIds.Count == totalDialTypes)
            return string.Empty;

        return $"AND DialTypeId IN ({string.Join(", ", validIds)}) ";
    }
}