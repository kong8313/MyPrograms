using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;
using Confirmit.NetCore.TaskSystem.Sdk;
using TaskDefinition = Confirmit.NetCore.TaskSystem.Sdk.TaskDefinition;

namespace Confirmit.CatiSupervisor.Api.Domain.Services;

public class TaskSystemService
{
    private const int LaunchCatiHubSynchronizationTaskTypeId = 185;
    private IConfirmitTaskSystemClient _taskSystemClient { get; set; }
    private ITaskManagementClient _taskManagementClient { get; set; }

    public TaskSystemService(IConfirmitTaskSystemClient taskSystemClient, ITaskManagementClient taskManagementClient) 
    {
        _taskSystemClient = taskSystemClient;
        _taskManagementClient = taskManagementClient;
    }

    public async Task<TaskDefinition> CreateTaskDefinition(int companyId, int hubId)
    {
        var taskDefinition = new TaskDefinition()
        {
            TaskType = LaunchCatiHubSynchronizationTaskTypeId,
            ProjectId = "",
            CmdLine = "",
            CreatedByUser = "SYSTEM",
            HubId = hubId,
            UserName = "SYSTEM",
            CompanyId = companyId,
            Comments = "Synchronize CATI data to hub",
        };

        return await _taskSystemClient.CreateTaskDefinition(taskDefinition);
    }
    
    public async Task DisableTaskDefinition(int taskDefinitionId)
    {
        await _taskSystemClient.DisableTask(taskDefinitionId);
    }

    public async Task<int> GetOrCreateTaskDefinition(int companyId, int hubId)
    {
        var existingTaskDefinition = await GetCatiSynchronizationTaskDefinition(companyId, hubId);
        
        if (existingTaskDefinition == null)
        {
            var newTaskDefinition = await CreateTaskDefinition(companyId, hubId);
            return newTaskDefinition.Id;
        }

        return existingTaskDefinition.Id;
    }

    public async Task<TaskDefinition> GetCatiSynchronizationTaskDefinition(int companyId, int hubId)
    {
        var response = await _taskManagementClient
            .GetTaskDefinition(companyId, hubId, LaunchCatiHubSynchronizationTaskTypeId);

        if (!response.IsSuccessful)
        {
            var error = response.Error;
            
            throw new ApiException(HttpStatusCode.BadRequest, $"Unable to get task definition for hub {hubId}: {error.Message}");
        }

        return response.Content?.Items?.FirstOrDefault();
    }
}