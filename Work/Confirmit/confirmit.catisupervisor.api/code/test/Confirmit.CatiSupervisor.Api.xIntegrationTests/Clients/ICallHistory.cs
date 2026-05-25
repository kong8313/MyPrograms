using Confirmit.CatiSupervisor.Api.Common.Utilities;
using Confirmit.CatiSupervisor.Api.Domain.Models;
using Refit;
using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    public interface ICallHistory
    {
        [Get("/callhistory")]
        [Headers("Accept: application/json")]
        Task<ApiResponse<ResourceCollection<CallHistory>>> GetCallHistory(int pageSize, int page,
            [Query(CollectionFormat.Multi)] string[] surveyId,
            [Query(Format = "yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff'Z'")] DateTime? startTime,
            [Query(Format = "yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff'Z'")] DateTime? endTime);

        [Get("/callhistory")]
        [Headers("Accept: application/x-ndjson")]
        Task<ApiResponse<HttpContent>> GetCallHistoryAsStream(
            [Query(CollectionFormat.Multi)] string[] surveyId,
            [Query(Format = "yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff'Z'")] DateTime? startTime,
            [Query(Format = "yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff'Z'")] DateTime? endTime);

        [Get("/callhistory/odata")]
        Task<ApiResponse<NetCore.Rest.Resource.ODataQueryResult<CallHistory>>> GetCallHistory([AliasAs("$top")] int top, [AliasAs("$skip")] int skip, [AliasAs("$orderby")] string orderby, [AliasAs("$filter")] string filter);
    }
}
