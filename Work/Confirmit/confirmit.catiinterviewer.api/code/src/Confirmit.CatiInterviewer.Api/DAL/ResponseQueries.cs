using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;
using Microsoft.Extensions.Caching.Memory;

namespace Confirmit.CatiInterviewer.Api.DAL;

public class ResponseQueries : IResponseQueries
{
    private readonly IMemoryCache _responsesCache;
    private static readonly TimeSpan FieldExistenceCacheTimeout = TimeSpan.FromMinutes(1);

    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public ResponseQueries(ISqlConnectionProvider sqlConnectionProvider, IMemoryCache responsesCache)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
        _responsesCache = responsesCache;
    }

    public async Task<string> GetCustomFieldFromResponse(string projectId, int interviewId, string fieldName)
    {
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(projectId);

        using var connection = surveyConnectionInfo.Connection;

        var tableId =
            await GetFieldResponseTableIdCached(connection, surveyConnectionInfo.SchemaName, fieldName, projectId);

        if (tableId is null)
            return null;

        return await GetValueFromResponseTable(connection, surveyConnectionInfo.SchemaName, tableId.Value, fieldName,
            projectId, interviewId);
    }

    public async Task<Dictionary<string, string>> GetCustomFieldFromCallHistoryLoop(string projectId, int interviewId,
        List<string> fieldNames)
    {
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(projectId);
        using var connection = surveyConnectionInfo.Connection;

        var result = new Dictionary<string, string>();

        var tableId = await GetFieldResponseTableIdCached(connection, surveyConnectionInfo.SchemaName,
            "callhistoryinfo", projectId);

        // If callhistoryinfo tableId doesn't exist, return empty dictionary
        if (tableId == null)
            return result;

        var responseTable = $"response{tableId}";
        var validFields = new List<string>();

        // Check which fields exist (with caching)
        foreach (var fieldName in fieldNames)
        {
            var exists = await CheckFieldExistsCached(connection, surveyConnectionInfo.SchemaName, responseTable,
                fieldName, projectId);
            if (exists)
            {
                validFields.Add(fieldName);
            }
        }

        if (!validFields.Any())
            return result;

        // Build dynamic query for all valid fields in one SQL query
        var selectColumns = string.Join(", ", validFields.Select(f =>
            $"CAST({f} AS NVARCHAR(MAX)) AS {f}"));

        var query = $@"
        SELECT TOP 1 {selectColumns}
        FROM {surveyConnectionInfo.SchemaName}.{responseTable}
        WHERE respid = @RespId ORDER BY callhistoryinfo DESC";

        var row = await connection.QuerySingleOrDefaultAsync<dynamic>(query, new { RespId = interviewId });

        if (row != null)
        {
            var dict = (IDictionary<string, object>)row;
            foreach (var fieldName in validFields)
            {
                if (dict.TryGetValue(fieldName, out var value) && value != null)
                {
                    result[fieldName] = value.ToString();
                }
            }
        }

        return result;
    }

    private async Task<string> GetValueFromResponseTable(IDbConnection connection, string schemaName, int tableId,
        string fieldName, string projectId, int interviewId)
    {
        var responseTable = $"response{tableId}";

        // Check if the table and column exist
        var exists = await CheckFieldExistsCached(connection, schemaName, responseTable, fieldName, projectId);
        if (!exists)
            return null;

        // Dynamically query the actual value from the response table
        var fieldValueQuery = $@"
            SELECT CAST({fieldName} AS NVARCHAR(MAX)) 
            FROM {schemaName}.{responseTable}
            WHERE respid = @RespId";

        return await connection.QuerySingleOrDefaultAsync<string>(fieldValueQuery, new { RespId = interviewId });
    }

    private async Task<bool> CheckFieldExistsCached(IDbConnection connection, string schemaName, string tableName,
        string fieldName, string projectId)
    {
        var cacheKey = $"FieldExists_Respondents_{projectId}_{fieldName}";

        return await _responsesCache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = FieldExistenceCacheTimeout;

            return await SqlHelpers.ColumnExistsAsync(connection, schemaName, tableName, fieldName);
        });
    }

    private async Task<int?> GetFieldResponseTableIdCached(IDbConnection connection, string schemaName,
        string fieldName, string projectId)
    {
        var cacheKey = $"ResponseTable_{projectId}_{fieldName}";

        return await _responsesCache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = FieldExistenceCacheTimeout;

            var query = $@"
                SELECT tableid 
                FROM [{schemaName}].[field]
                WHERE fieldname = @FieldName";

            return await connection.QuerySingleOrDefaultAsync<int?>(query, new { FieldName = fieldName });
        });
    }
}
