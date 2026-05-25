using System.Collections.Generic;
using System.Threading.Tasks;
using Refit;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;

[Headers(@"Accept: application/json")]
public interface ITaskManagementClient
{
    [Get("/taskdefinitions/?$skip={skip}&$top={take}&$filter=(CompanyId eq {companyId}) and (TaskTypeId eq {taskType}) and (HubId eq {hubId})&$orderby=Id desc")]
    Task<ApiResponse<TaskDefinitionListResource>> GetTaskDefinition(int companyId, int hubId,int taskType, int skip, int take);
}

public class TaskDefinitionListResource
{
    public List<TaskDefinition> Items { get; set; }
    public int TotalCount { get; set; }
}

public class TaskDefinition
{
    public int Id { get; set; }
    public string TaskType { get; set; }
    public string Comment { get; set; }
    public string UserId { get; set; }
    public string CreatedByUserId { get; set; }
    public int CompanyId { get; set; }
    public int? ReportNumber { get; set; }
    public long? HubId { get; set; }
    public int? HierarchyId { get; set; }
    public string ProjectId { get; set; }
}