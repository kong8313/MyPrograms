using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSamples
{
    public int BatchId { get; set; }

    public int SurveySid { get; set; }

    public int State { get; set; }

    public string StateDescription { get; set; }

    public DateTime StartedTime { get; set; }

    public DateTime? FinishedTime { get; set; }

    public int CountInterviews { get; set; }

    public int SampleType { get; set; }
}
