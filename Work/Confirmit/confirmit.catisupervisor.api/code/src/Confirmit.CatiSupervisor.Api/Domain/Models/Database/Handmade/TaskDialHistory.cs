using System;
using System.Collections.Generic;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;

public class TaskDialHistory
{
    public long DialId { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime FinishTime { get; set; }
    public string DialerCallerId { get; set; }
    public string TelephoneNumber { get; set; }
    public CallOutcome? DialerCallOutcome { get; set; }
    public int? RingTime { get; set; }
    public Dictionary<string, string> CallOutcomeMetadata { get; set; }
}