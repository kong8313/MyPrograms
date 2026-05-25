using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvAsyncOperationQueue
{
    public int Id { get; set; }

    public bool IsInitiatedBySystem { get; set; }

    public byte Type { get; set; }

    public string Title { get; set; }

    public byte State { get; set; }

    public string Parameters { get; set; }

    public int SurveySid { get; set; }

    public int Priority { get; set; }

    public DateTime QueuedDate { get; set; }

    public DateTime? StartedDate { get; set; }

    public DateTime? FinishedDate { get; set; }

    public DateTime? HeartBeat { get; set; }

    public int TotalItemsCount { get; set; }

    public int ProcessedItemsCount { get; set; }

    public int FailedItemsCount { get; set; }

    public string CreatedBySupervisorName { get; set; }

    public string AbortedBySupervisorName { get; set; }

    public string Server { get; set; }

    public string Error { get; set; }

    public string Text { get; set; }

    public int CallCenterId { get; set; }
}
