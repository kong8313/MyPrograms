using System;
using System.Collections.Generic;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;

public class TaskContext
{
    public TaskContext()
    {
        DialHistories = new List<TaskDialHistory>();
    }

    public List<TaskDialHistory> DialHistories { get; set; }

    public TransferOptions TransferOptions { get; set; }

    public long? ActiveDialId { get; set; }

    public string TransferId { get; set; }

    public DateTime? ActiveDialStart { get; set; }
    public string ActiveDialDialerCallerId { get; set; }
    public string ActiveDialTelephoneNumber { get; set; }
    public int? ActiveDialRingTime { get; set; }
    public CallOutcome? ActiveDialCallOutcome { get; set; }
    public Dictionary<string, string> ActiveDialCallOutcomeMetadata { get; set; }

    public bool? IsLiveMonitoringEnabled { get; set; }

    public long CurrentCampaignId { get; set; }
}