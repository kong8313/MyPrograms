using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.Hub.Sdk.Hub;
using Confirmit.Hub.Sdk.Hub.Model;
using Confirmit.NetCore.Api.Extensions;
using Confirmit.NetCore.Rest.Resource;
using Microsoft.AspNetCore.Http;
using Microsoft.OData.Edm;

namespace Confirmit.CatiSupervisor.Api.Domain.Services;

public class HubsSynchronizationService
{
    private readonly HubQueries _hubQueries;
    private readonly ChangeTrackingQueries _changeTrackingQueries;
    private readonly IHubClient _hubClient;
    private readonly TaskSystemService _taskSystemService;
    private readonly IHubSurveyClient _hubSurveyClient;
    private readonly SystemSettingsProvider _settingsProvider;

    public HubsSynchronizationService(
        HubQueries hubQueries, 
        ChangeTrackingQueries changeTrackingQueries, 
        IHubClient hubClient, 
        TaskSystemService taskSystemService, 
        IHubSurveyClient hubSurveyClient,
        SystemSettingsProvider settingsProvider)
    {
        _hubQueries = hubQueries;
        _changeTrackingQueries = changeTrackingQueries;
        _hubClient = hubClient;
        _taskSystemService = taskSystemService;
        _hubSurveyClient = hubSurveyClient;
        _settingsProvider = settingsProvider;
    }

    public Task<List<BvHubDataChangeTracking>> GetCatiHubsWithSynchronization(int companyId)
    {
        return _hubQueries.GetCatiHubsWithSynchronization(companyId);
    }

    public async Task<int> UpdateHubSynchronizationSettings(int companyId, int hubId, HubSynchronizationDto hubSynchronizationDto)
    {
        var hub = await _hubClient.GetHubs(1, 0, filter: $"companyId eq {companyId} and hubId eq {hubId}");
        // If no hubs returned = user has no access for editing
        if (!hub.IsSuccessStatusCode || hub.Content?.Items?.Count() < 1)
        {
            throw new ApiException(HttpStatusCode.BadRequest, "NoManagePermissionEdit");
        }
        return await _hubQueries.UpdateHubSynchronizationSettings(companyId, hubId, hubSynchronizationDto);
    }

    public async Task RemoveHubFromSynchronization(int companyId, int hubId)
    {
        var response = await _hubSurveyClient.DeleteCatiCallHistory(hubId);
        if (response.StatusCode == HttpStatusCode.Forbidden)
        {
            throw new ApiException(HttpStatusCode.BadRequest, "NoManagePermissionDelete");
        }

        await _hubQueries.RemoveHubFromSynchronization(companyId, hubId);
        var existingTaskDefinition = await _taskSystemService.GetCatiSynchronizationTaskDefinition(companyId, hubId);
        if (existingTaskDefinition != null)
        {
            await _taskSystemService.DisableTaskDefinition(existingTaskDefinition.Id);
        }
    }
    
    public async Task<IEnumerable<HubResource>> GetHubsData(int companyId,  List<BvHubDataChangeTracking> hubsToInclude, string searchText = "", bool shouldExcludeHubs = false)
    {
        var hubCondition = shouldExcludeHubs ? "not" : "";
        var filter = $"companyId eq {companyId} and {hubCondition}(hubId in [{string.Join(",", hubsToInclude.Select(x => x.HubId))}])";

        if (!string.IsNullOrEmpty(searchText))
        {
            filter += $" and contains(name, '{searchText}')";
        }
        
        var hubs = await _hubClient.GetHubs(1000, 0, filter: filter);
        
        if (hubs == null)
        {
            throw new ApiException(HttpStatusCode.BadRequest, "Hub service returned null response.");
        }

        if (!hubs.IsSuccessStatusCode)
        {
            var errorMessage = string.IsNullOrEmpty(hubs.Error.Message) ? "Unknown error occurred while fetching hubs." : hubs.Error.Message;
            
            throw new ApiException(HttpStatusCode.BadRequest, $"Failed to fetch hubs: {errorMessage}");
        }
        
        return hubs.Content?.Items ?? [];
    }

    public async Task AddCatiCallHistoryToSmartHub(int companyId, int hubId)
    {
        var existingCallHistoryDataSet = await _hubSurveyClient.GetCatiCallHistory(hubId);
        // Data set already exists
        if (existingCallHistoryDataSet.Content != null)
        {
            return;
        }
        if (existingCallHistoryDataSet.StatusCode == HttpStatusCode.Forbidden)
        {
            throw new ApiException(HttpStatusCode.BadRequest, "NoManagePermissionAdd");
        }

        var taskDefinitionId = await _taskSystemService.GetOrCreateTaskDefinition(companyId, hubId);
        await _hubSurveyClient.AddCatiCallHistory(hubId, new AddCatiCallHistoryResource(){Name = "CatiCallHistory", BasePublicName = "CatiCallHistory", TaskDefinitionId = taskDefinitionId});
    }
    
    public async Task<int> AddHubForSynchronization(int companyId, HubSynchronizationDto dto)
    {
        var existingHub = await _hubQueries.GetCatiHubWithSynchronization(companyId, dto.HubId);
        if (existingHub != null)
        {
            throw new ApiException(HttpStatusCode.BadRequest, "Specified hub is already added for synchronization");
        }

        await _changeTrackingQueries.EnableChangeTrackingForCATITables(companyId);
        await _changeTrackingQueries.EnableChangeTrackingForConfirmlog();
        await AddCatiCallHistoryToSmartHub(companyId, dto.HubId);
        await _hubQueries.AddHubForCatiDataSynchronization(companyId, dto);

        return dto.HubId;
    }
    
    public async Task<ODataQueryResult<SynchronizedHubDto>> GetSynchronizedHubs(
        int companyId,
        HttpRequest request,
        IEdmModel edmModel)
    {
        var hubsWithSync = await GetCatiHubsWithSynchronization(companyId);
        var hubs = await GetHubsData(companyId, hubsWithSync);

        var hubById = hubs.ToDictionary(x => x.HubId, x => x);

        var hubsWithNamesQuery = HubsWithNamesQuery(hubsWithSync, hubById);

        var filterResult = hubsWithNamesQuery.ApplyQuery(request, edmModel);
        
        foreach (var item in filterResult.Items)
        {
            if (!hubById.ContainsKey(item.HubId))
            {
                item.IsDisabledForUser = true;
            }
        }
        
        return filterResult;
    }

    private IQueryable<SynchronizedHubDto> HubsWithNamesQuery(List<BvHubDataChangeTracking> hubsWithSynchronization, Dictionary<long, HubResource> hubById)
    {
        var retentionPeriod = _settingsProvider.CallHistoryHubRetentionPeriod;
            
        return hubsWithSynchronization.Select(x => new SynchronizedHubDto
        {
            HubId = x.HubId,
            LastPublishedCatiChangeTrackingVersion = x.LastPublishedCatiChangeTrackingVersion,
            LastPublishedSessionsChangeTrackingVersion = x.LastPublishedSessionsChangeTrackingVersion,
            LastPublishedTime = x.LastPublishedTime,
            ShouldSyncSessions = x.ShouldSyncSessions,
            ShouldSyncBreaks = x.ShouldSyncBreaks,
            CallHistorySyncType = (CallHistorySyncType)x.CallHistorySyncType,
            ForceSyncSessions = x.ForceSyncSessions,
            ForceSyncBreaks = x.ForceSyncBreaks,
            ForceSyncCallHistory = x.ForceSyncCallHistory,
            HubName = hubById.TryGetValue(x.HubId, out var hub) ? hub.Name : string.Empty,
            RetentionPeriod = retentionPeriod,
        }).AsQueryable();
    }
}