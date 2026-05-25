using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface ISurveyQuotas
{
    [Get("/surveys/{projectId}/quotas")]
    public Task<ApiResponse<IEnumerable<Quota>>> GetQuotas(string projectId);

    [Get("/surveys/{projectId}/quotas/clusteringparameters")]
    public Task<ApiResponse<QuotaClusteringParameters>> GetQuotaClusteringParameters(string projectId);

    [Put("/surveys/{projectId}/quotas/clusteringparameters")]
    public Task<IApiResponse> UpdateQuotaClusteringParameters(string projectId, [Body] QuotaClusteringParameters parameters);

    [Delete("/surveys/{projectId}/quotas/clusteringparameters")]
    public Task<IApiResponse> ResetQuotaClusteringParameters(string projectId);

    [Get("/surveys/{projectId}/quotas/balancingparameters")]
    public Task<ApiResponse<QuotaBalancingConfiguration>> GetQuotaBalancingParameters(string projectId);

    [Put("/surveys/{projectId}/quotas/balancingparameters")]
    public Task<IApiResponse> UpdateQuotaBalancingParameters(string projectId, [Body] QuotaBalancingConfiguration parameters);

    [Delete("/surveys/{projectId}/quotas/balancingparameters")]
    public Task<IApiResponse> ResetQuotaBalancingParameters(string projectId);
}