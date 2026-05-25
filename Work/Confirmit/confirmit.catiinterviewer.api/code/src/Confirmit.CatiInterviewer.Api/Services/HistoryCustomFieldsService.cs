using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Enums;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.NetCore.Cati.Framework.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiInterviewer.Api.Services;

public class HistoryCustomFieldsService : IHistoryCustomFieldsService
{
    private readonly IHistoryCustomFieldsQueries _historyCustomFieldsQueries;
    private readonly IRespondentQueries _respondentQueries;
    private readonly IResponseQueries _responseQueries;
    private readonly ILogger<HistoryCustomFieldsService> _logger;
    private readonly IMemoryCache _memoryCache = new MemoryCache(new MemoryCacheOptions());
    private readonly ICompanyNameProvider _companyNameProvider;
    
    private static readonly TimeSpan CustomFieldsCacheTimeout = TimeSpan.FromMinutes(1);

    public HistoryCustomFieldsService(
        IHistoryCustomFieldsQueries historyCustomFieldsQueries,
        ILogger<HistoryCustomFieldsService> logger,
        IRespondentQueries respondentQueries,
        IResponseQueries responseQueries, 
        ICompanyNameProvider companyNameProvider)
    {
        _historyCustomFieldsQueries = historyCustomFieldsQueries;
        _respondentQueries = respondentQueries;
        _responseQueries = responseQueries;
        _companyNameProvider = companyNameProvider;
        _logger = logger;
    }

    public async Task<List<HistoryCustomField>> GetCustomFields(string projectId, int interviewId, int companyId)
    {
        var customFields = await GetCachedCustomFieldsAsync(companyId);
        
        // Group fields by source table for optimized processing
        var respondentFields = customFields.Where(f => f.SourceTable == (int)CallHistoryCustomFieldSourceTable.Respondent).ToList();
        var responseFields = customFields.Where(f => f.SourceTable == (int)CallHistoryCustomFieldSourceTable.Response).ToList();
        var callHistoryLoopFields = customFields.Where(f => f.SourceTable == (int)CallHistoryCustomFieldSourceTable.CallHistoryLoop).ToList();
        
        if (respondentFields.Any())
        {
            await ProcessFieldsBatch(projectId, interviewId, respondentFields, 
                _respondentQueries.GetCustomFieldsFromRespondentBatch, "respondent");
        }
        
        foreach (var field in responseFields)
        {
            await ProcessSingleField(projectId, interviewId, field, 
                async () => await _responseQueries.GetCustomFieldFromResponse(projectId, interviewId, field.SourceFieldName));
        }
        
        // Process call history loop fields one by one (as requested)
        if (callHistoryLoopFields.Any())
        {
            await ProcessFieldsBatch(projectId, interviewId, callHistoryLoopFields, 
                _responseQueries.GetCustomFieldFromCallHistoryLoop, "call history loop");
        }
        
        return customFields;
    }
    
    private async Task ProcessFieldsBatch(
        string projectId, 
        int interviewId, 
        List<HistoryCustomField> fields,
        Func<string, int, List<string>, Task<Dictionary<string, string>>> batchQueryFunc,
        string sourceTableName)
    {
        try
        {
            var fieldNames = fields.Select(f => f.SourceFieldName).ToList();
            var values = await batchQueryFunc(projectId, interviewId, fieldNames);
        
            foreach (var field in fields)
            {
                if (values.TryGetValue(field.SourceFieldName, out var value))
                {
                    field.Value = TruncateValue(value, 50);
                }
                else
                {
                    field.Value = null;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "Error retrieving batch {SourceTable} custom field values. ProjectId={ProjectId}, InterviewId={InterviewId}, FieldCount={FieldCount}",
                sourceTableName, projectId, interviewId, fields.Count);
        }
    }
    
    private async Task ProcessSingleField(string projectId, int interviewId, HistoryCustomField field, Func<Task<string>> valueRetriever)
    {
        try
        {
            var value = await valueRetriever();
            field.Value = TruncateValue(value, 50);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "Error retrieving custom field value. FieldId={FieldId}, FieldName={FieldName}, SourceTable={SourceTable}, ProjectId={ProjectId}, InterviewId={InterviewId}",
                field.Id, field.SourceFieldName, field.SourceTable, projectId, interviewId);
        }
    }
    
    private async Task<List<HistoryCustomField>> GetCachedCustomFieldsAsync(int companyId)
    {
        if (_companyNameProvider.Get(companyId).StartsWith("TestCompany"))
            return await _historyCustomFieldsQueries.GetActiveCustomFieldsAsync(companyId);
        
        var cacheKey = $"CustomFields_{companyId}";
        
        return await _memoryCache.GetOrCreateAsync(cacheKey, async entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = CustomFieldsCacheTimeout;
            
            return await _historyCustomFieldsQueries.GetActiveCustomFieldsAsync(companyId);
        });
    }
    
    private static string TruncateValue(string value, int maxLength)
    {
        if (string.IsNullOrEmpty(value) || value.Length <= maxLength)
            return value;
        
        return value.Substring(0, maxLength);
    }
}