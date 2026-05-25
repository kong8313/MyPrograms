using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using Refit;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients
{
    [Headers(@"Accept: application/json")]
    public interface IProjectsClient
    {
        [Get("/projects/?$skip={skip}&$top={take}&$filter=(CompanyId in ({companyIds})) and (IsDeployedAsCati eq true)&$orderby=Id+asc&objectPermission={objectPermission}")]
        Task<ApiResponse<List<Project>>> GetProjects(string companyIds, int objectPermission, int skip, int take);

        [Get("/projects/?$filter=(CompanyId eq {companyId}) and (IsDeployedAsCati eq true) and (ProjectId eq '{projectId}')&objectPermission={objectPermission}")]
        Task<ApiResponse<List<Project>>> GetProjectById(int companyId, string projectId, int objectPermission);
        [Get("/projects/{projectId}/currentusereffectivepermissions")]
        Task<ProjectPermissions> GetProjectPermissionsAsync([AliasAs("projectId")] string projectId);

    }

    public class Project
    {
        public long Id { get; set; }
        public string ProjectId { get; set; }
    }
}

public class ProjectPermissions
{
    public AccessLevel AccessLevel { get; set; }
    public List<ProjectObjectPermission> ObjectPermissions { get; set; }
}

public enum ProjectObjectPermission
{
    AdministrateProject,
    AdministrateOnlineCoding,
    CodeOpenText,
    SuperviseCapi,
    SuperviseCati
}