using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Rest.Resource;
using Refit;
using System.Net.Http;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{

    public interface IInterviews
    {
        [Get("/surveys/{projectId}/interviews/callManagement")]
        [Headers("Accept: application/json")]
        Task<ResourceCollection<CallManagementInterviewsListItem>> GetInterviewsOld(
           string projectId,
           QueryType mode,
           [AliasAs("$top")] int? top,
           [AliasAs("$skip")] int? skip,
           [AliasAs("$orderby")] string orderby = "InterviewID",
           [AliasAs("$filter")] string filter = "true",
           int? customFilter = null,
           InterviewsTimezoneSettings timezoneSettings = InterviewsTimezoneSettings.Local
           );

        [Get("/surveys/{projectId}/interviews/odata")]
        [Headers("Accept: application/json")]
        Task<ODataQueryResult<InterviewsListItemOdata>> GetInterviewsWithOData(string projectId, [AliasAs("$top")] int top, [AliasAs("$skip")] int skip, [AliasAs("$orderby")] string orderby, [AliasAs("$filter")] string filter);

        [Get("/surveys/{projectId}/interviews")]
        [Headers("Accept: application/x-ndjson")]
        Task<ApiResponse<HttpContent>> GetInterviewsStream(string projectId,
            [Query(CollectionFormat.Multi)] int[] extendedStatusId,
            [Query(CollectionFormat.Multi)] CallState[] callState,
            bool? scheduled,
            string assignedResourceName,
            string lastInterviewerName);

        [Get("/surveys/{projectId}/interviews")]
        [Headers("Accept: application/json")]
        Task<ResourceCollection<InterviewsListItem>> GetInterviews(string projectId,
            int pageSize,
            int page,
            [Query(CollectionFormat.Multi)] int[] extendedStatusId,
            [Query(CollectionFormat.Multi)] CallState[] callState,
            bool? scheduled,
            string assignedResourceName,
            string lastInterviewerName);

        [Get("/surveys/{projectId}/interviews/withShiftTypeCount")]
        Task<int> GetNumberOfCallsWithNonDefaultShiftType(string projectId);
    }
}
