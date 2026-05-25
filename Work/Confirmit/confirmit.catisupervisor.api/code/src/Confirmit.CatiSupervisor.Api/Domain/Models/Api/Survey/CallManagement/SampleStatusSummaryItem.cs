namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;

public class SampleStatusSummaryItem
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Count { get; set; }
    public int DisabledByQuotaCalls { get; set; }
    public int EnabledCalls { get; set; }
    public int ScheduledCalls { get; set; }
    public int DisabledCalls { get; set; }
}