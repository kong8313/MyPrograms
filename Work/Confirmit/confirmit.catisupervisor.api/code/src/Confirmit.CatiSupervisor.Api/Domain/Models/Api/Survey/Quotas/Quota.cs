namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;

public class Quota
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Table { get; set; }
    public string[] Fields { get; set; }
}