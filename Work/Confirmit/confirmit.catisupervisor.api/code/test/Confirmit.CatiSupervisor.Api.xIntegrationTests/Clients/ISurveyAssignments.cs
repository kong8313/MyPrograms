using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.NetCore.Rest.Resource;
using Refit;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface ISurveyAssignments
    {
        [Get("/surveys/{projectId}/assignments")]
        Task<ApiResponse<ODataQueryResult<SurveyAssignmentListItem>>> GetAssignments(string projectId, [AliasAs("$top")] int top, [AliasAs("$skip")] int skip, [AliasAs("$orderby")] string orderby, [AliasAs("$filter")] string filter);

        [Post("/surveys/{projectId}/assignments")]
        Task<IApiResponse> SetAssignments(string projectId, [Body] List<int> personOrGroupIds);

        [Post("/surveys/assignments/items")]
        Task<IApiResponse<List<AssignmentItem>>> PrepareToAssign([Body] List<AssignmentItem> personOrGroupNames);

        [Delete("/surveys/{projectId}/assignments")]
        Task<IApiResponse> DeleteAssignments(string projectId, [Body] List<int> personOrGroupIds);

        [Patch("/surveys/{projectId}/assignments")]
        Task<IApiResponse> ReplaceAssignments(string projectId, [Body] List<int> personOrGroupIds, bool surveyAssignmentsOnly);

        [Delete("/surveys/{projectId}/callassignments")]
        Task<IApiResponse> DeleteCallAssignments(string projectId, [Body] List<int> personOrGroupIds);
    }
}