using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.Quotas;

public class QuotaCellsCountersStates
{
    public int QuotaId { get; set; }
    public List<QuotaCellCountersState> CellsCountersStates { get; set; }
}
public class QuotaCellCountersState
{
    public int CellId { get; set; }

    public QuotaCellCounters OldCounters { get; set; }

    public QuotaCellCounters ActualCounters { get; set; }
}
public class QuotaCellCounters
{
    public int Counter { get; set; }

    public int Limit { get; set; }

    public bool Disabled { get; set; }

    public int LiveCounter { get; set; }

    public int LiveLimit { get; set; }

    public bool IsOptimistic { get; set; }
}