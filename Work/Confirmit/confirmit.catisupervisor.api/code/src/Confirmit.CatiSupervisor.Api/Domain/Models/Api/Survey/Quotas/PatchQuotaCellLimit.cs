namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;

public class PatchQuotaCellLimit : PatchQuotaCell
{
    public int Limit { get; set; }
}