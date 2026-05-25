using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.Api.DAL;

public class RespondentQueries : IRespondentQueries
{
    private readonly IMemoryCache _respondentsCache;
    private static readonly TimeSpan FieldExistenceCacheTimeout = TimeSpan.FromMinutes(1);
    
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public RespondentQueries(ISqlConnectionProvider sqlConnectionProvider, IMemoryCache respondentsCache)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
        _respondentsCache = respondentsCache;
    }

    public async Task<List<string>> GetRespondentTableColumns(string projectId)
    {
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(projectId);

        var query = $"SELECT * FROM [{surveyConnectionInfo.SchemaName}].[respondent] WHERE 1 <> 1";
        var reader = await surveyConnectionInfo.Connection.ExecuteReaderAsync(query);
        await reader.ReadAsync();

        var columns = new List<string>();
        for (int i = 0; i < reader.FieldCount; i++)
        {
            columns.Add(reader.GetName(i));
        }

        return columns;
    }

    public async Task<Dictionary<string, object>> GetRespondentVariables(string projectId, int respId, IEnumerable<string> columnNames)
    {
        var result = new Dictionary<string, object>();

        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(projectId);

        var selectedColumns = string.Join(',', columnNames.Select(x => $"[{x}]"));
        var query = $"SELECT {selectedColumns} FROM [{surveyConnectionInfo.SchemaName}].[respondent] WHERE respId = @RespId";

        var reader = await surveyConnectionInfo.Connection.ExecuteReaderAsync(query, new { RespId = respId });


        if (await reader.ReadAsync())
        {
            foreach (var columnName in columnNames)
            {
                var value = reader[columnName] != DBNull.Value ? reader[columnName] : null;
                result.Add(columnName, value);
            }
        }
        
        return result;
    }
        
    public async Task<Dictionary<string, string>> GetCustomFieldsFromRespondentBatch(string projectId, int interviewId, List<string> fieldNames)
    {
        var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(projectId);
        using var connection = surveyConnectionInfo.Connection;
            
        var result = new Dictionary<string, string>();
        var validFields = new List<string>();
            
        // Check which fields exist (with caching)
        foreach (var fieldName in fieldNames)
        {
            var exists = await CheckFieldExistsCached(connection, surveyConnectionInfo.SchemaName, "respondent", fieldName, projectId);
            if (exists)
            {
                validFields.Add(fieldName);
            }
        }
            
        if (!validFields.Any())
            return result;
            
        // Build dynamic query for all valid fields
        var selectColumns = string.Join(", ", validFields.Select(f => 
            $"CAST({f} AS NVARCHAR(MAX)) AS {f}"));
            
        var query = $@"
                SELECT {selectColumns}
                FROM {surveyConnectionInfo.SchemaName}.respondent 
                WHERE respID = @RespId";
            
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
    
    private async Task<bool> CheckFieldExistsCached(IDbConnection connection, string schemaName, string tableName, string fieldName, string projectId)
    {
        var cacheKey = $"FieldExists_Respondents_{projectId}_{fieldName}";
            
        return await _respondentsCache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = FieldExistenceCacheTimeout;
                
            return await SqlHelpers.ColumnExistsAsync(connection, schemaName, tableName, fieldName);
        });
    }
}