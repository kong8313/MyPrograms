using AuthoringService;
using QuotaLimitPriority = Confirmit.SurveyDesign.Model.Quotas.QuotaLimitPriority;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;

public class PatchQuotaCellBalancingPriority : PatchQuotaCell
{
    public QuotaLimitPriority BalancingPriority { get; set; }
}