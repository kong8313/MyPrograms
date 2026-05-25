using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.Cati.Agent.Domain.Models.Database;
using Confirmit.Cati.Agent.Infrastructure.Settings;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;
using Confirmit.NetCore.Identity.Sdk.Clients;
using Confirmit.NetCore.TaskSystem.Sdk;
using Microsoft.Extensions.Logging;
using Refit;
using TaskStatus = Confirmit.NetCore.TaskSystem.Sdk.TaskStatus;

namespace Confirmit.Cati.Agent.Domain.Services;

public class HubSynchronizationService(
    HubQueries hubQueries,
    ILogger<HubSynchronizationService> logger,
    IConfirmitTrustedClient client,
    CallHistoryHubSettingsProvider callHistoryHubSettingsProvider,
    ITaskManagementClient taskManagementClient,
    IConfirmitTaskSystemClient taskSystemClient)
    : IHubSynchronizationService
{
    private const int LaunchCatiHubSynchronizationTaskTypeId = 185;

    public async Task<List<BvHubDataChangeTracking>> GetHubsForSynchronization(int companyId)
    {
        var sleepPeriod = callHistoryHubSettingsProvider.SyncSleepPeriod(companyId).TotalMinutes;
        var (isChangeTrackingEnabled, latestChangeTrackingVersionInCompany) = await hubQueries.GetLatestChangeTrackingVersionInCompany(companyId);
        return !isChangeTrackingEnabled ? new List<BvHubDataChangeTracking>() : (await hubQueries.GetCatiHubsForSynchronization(companyId, latestChangeTrackingVersionInCompany, sleepPeriod)).ToList();
    }

    public async Task SynchronizeHubs(int companyId)
    {
        var hubsToSynchronize = await GetHubsForSynchronization(companyId);
        foreach (var hubsToSync in hubsToSynchronize)
        {
            var taskDefinition = await client.InvokeAsync(Constants.TaskSystemScopes, () => taskManagementClient.GetTaskDefinition(companyId, hubsToSync.HubId, LaunchCatiHubSynchronizationTaskTypeId, 0, 1));
            if (IsTaskDefinitionResponseSuccess(taskDefinition) && await IsHubSynchronizingTaskNotRunning(taskDefinition.Content.Items[0].Id))
            {
                logger.LogInformation($"Starting hub syncing: {hubsToSync.HubId}");
                 await client.InvokeAsync(Constants.TaskSystemScopes, () => taskSystemClient.RunTaskAsync(taskDefinition.Content.Items[0].Id, LaunchCatiHubSynchronizationTaskTypeId)); 
            }
            else
            {
                if (!taskDefinition.IsSuccessful)
                {
                    logger.LogError($"GetTaskDefinition failed for hub: {hubsToSync.HubId} with status code: {taskDefinition.StatusCode} and message: {taskDefinition.Error.Message}. Authorization header: {taskDefinition.RequestMessage.Headers.Authorization}. Response header: {taskDefinition.Headers.WwwAuthenticate}.");
                } else if (!taskDefinition.Content.Items.Any())
                {
                    logger.LogError($"No task definition found for hub: {hubsToSync.HubId}");
                }
                else
                {
                    logger.LogInformation($"Hub syncing task is already running. HubId {hubsToSync.HubId}");
                }
            }
        }
    }

    private bool IsTaskDefinitionResponseSuccess(ApiResponse<TaskDefinitionListResource> taskDefinition)
    {
        return taskDefinition.IsSuccessful && taskDefinition.Content.Items.Any();
    }

    private async Task<bool> IsHubSynchronizingTaskNotRunning(int taskDefinitionId)
    {
        try
        {
            var currentTask = await client.InvokeAsync(Constants.TaskSystemScopes,
                () => taskSystemClient.GetLatestTaskInstancesAsync(taskDefinitionId, 10));

            return currentTask == null || !currentTask.Any(x => x.IsActive && (x.Status == TaskStatus.Executing || x.Status == TaskStatus.Queue));
        }
        catch (Exception ex)
        {
            logger.LogError(ex, $"Couldn't get running cati hubload tasks with taskDefinitionId {taskDefinitionId}");
        }

        return false;
    }
}