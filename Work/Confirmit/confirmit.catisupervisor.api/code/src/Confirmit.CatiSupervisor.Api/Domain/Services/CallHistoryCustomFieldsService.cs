using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

namespace Confirmit.CatiSupervisor.Api.Domain.Services;

public class CallHistoryCustomFieldsService
{
    private readonly CallHistoryCustomFieldsQueries _customFieldsQueries;

    public CallHistoryCustomFieldsService(CallHistoryCustomFieldsQueries customFieldsQueries)
    {
        _customFieldsQueries = customFieldsQueries;
    }

    public async Task<List<CallHistoryCustomField>> GetCallHistoryCustomFields()
    {
        var bvCustomFields = await _customFieldsQueries.GetCustomHistoryFields();

        return bvCustomFields.Select(x => new CallHistoryCustomField() {
            Id = x.Id,
            Description = x.Description,
            DisplayName = x.DisplayName,
            SourceTable = (CallHistoryCustomFieldSourceTable)x.SourceTable,
            SourceFieldName = x.SourceFieldName,
            IsActive = x.IsActive
        }).ToList();
    }

    public async Task SetCallHistoryCustomFields(List<CallHistoryCustomField> customFields)
    {
        ValidateCustomFields(customFields);

        var bvCustomFields = customFields.Select(x => new BvHistoryCustomFields() {
            Id = x.Id,
            Description = x.Description,
            DisplayName = x.DisplayName,
            SourceTable = (int)x.SourceTable,
            SourceFieldName = x.SourceFieldName,
            IsActive = x.IsActive
        }).ToList();

        await _customFieldsQueries.SetCustomHistoryFields(bvCustomFields);
    }

    private void ValidateCustomFields(List<CallHistoryCustomField> customFields)
    {
        if (customFields is null)
            throw new ApiException(HttpStatusCode.BadRequest, "not null customFields definition required");

        if (customFields.Count() > 5)
            throw new ApiException(HttpStatusCode.BadRequest, "custom fields count must be less or equal to 5");

        if (customFields.Any(x => x is null))
            throw new ApiException(HttpStatusCode.BadRequest, "not null custom field configuration is required");
        
        if (customFields.DistinctBy(x => x.Id).Count() != customFields.Count())
            throw new ApiException(HttpStatusCode.BadRequest, "custom fields ids must be unique");

        foreach (var customField in customFields)
        {
            if (customField.Id is < 1 or > 5)
                throw new ApiException(HttpStatusCode.BadRequest, "custom field id must be between 1 and 5");

            if (!Enum.IsDefined(typeof(CallHistoryCustomFieldSourceTable), customField.SourceTable))
                throw new ApiException(HttpStatusCode.BadRequest, "invalid source table");
            
            if(customField.DisplayName?.Length > 50)
                throw new ApiException(HttpStatusCode.BadRequest, "display name length must be less or equal to 50");
            
            if (string.IsNullOrWhiteSpace(customField.SourceFieldName))
                throw new ApiException(HttpStatusCode.BadRequest, "not empty source field name is required");
            
            if(customField.SourceFieldName.Length > 50)
                throw new ApiException(HttpStatusCode.BadRequest, "Source Field Name length must be less or equal to 50");

            if (customField.Description?.Length > 255)
                throw new ApiException(HttpStatusCode.BadRequest, "Description length must be less or equal to 255");

        }
    }
}