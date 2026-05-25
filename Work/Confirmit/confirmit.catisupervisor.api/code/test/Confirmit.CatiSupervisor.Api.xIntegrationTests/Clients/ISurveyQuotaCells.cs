using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

public interface ISurveyQuotaCells
{
    [Get("/surveys/{projectId}/quotacells")]
    public Task<AggregatedQuotasResponse> GetQuotas(
        string projectId,
        bool withDailyAchievedCount,
        bool withCallData,
        bool withVariablesData,
        [AliasAs("$top")] int top,
        [AliasAs("$skip")] int skip,
        [AliasAs("$orderby")] string orderby,
        [AliasAs("$filter")] string filter);
    
    [Patch("/surveys/{projectId}/quotacells")]
    public Task<HttpResponseMessage> UpdateQuotaLimits(
        string projectId,
        [Body] PatchQuotaCellLimit[] quotaCells);
    
    [Patch("/surveys/{projectId}/quotacells/balancingpriority")]
    public Task<IApiResponse> UpdateQuotaBalancingPriority(
        string projectId,
        [Body] PatchQuotaCellBalancingPriority[] quotaCells);

    [Patch("/surveys/{projectId}/quotacells/disabledstate")]
    public Task<IApiResponse> UpdateIsDisabledState(
        string projectId,
        [Body] PatchQuotaCellDisabledState[] quotaCells);
}