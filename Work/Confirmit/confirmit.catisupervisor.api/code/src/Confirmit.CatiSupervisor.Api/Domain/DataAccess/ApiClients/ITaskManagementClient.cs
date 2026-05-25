using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.NetCore.TaskSystem.Sdk;
using Refit;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;

[Headers(@"Accept: application/json")]
public interface ITaskManagementClient
{
    [Get("/taskdefinitions/?$skip=0&$top=1&$filter=(CompanyId eq {companyId}) and (TaskTypeId eq {taskType}) and (HubId eq {hubId})")]
    Task<ApiResponse<TaskDefinitionListResource>> GetTaskDefinition(int companyId, int hubId,int taskType);
}

public class TaskDefinitionListResource
{
    public List<TaskDefinition> Items { get; set; }
    public int TotalCount { get; set; }
}

