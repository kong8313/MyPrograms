using Confirmit.NetCore.Rest.Resource;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;

public class AggregatedQuotasResponse
{
    public ODataQueryResult<QuotaCellWithAggregatedData> Data { get; set; }
    public bool IsBalancingEnabled { get; set; }
    public bool IsOptimisticQuotaEnabled { get; set; }
}