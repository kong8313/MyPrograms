using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSampleStatusSummaryDelta
{
    public long Id { get; set; }

    public int SurveySid { get; set; }

    public int Its { get; set; }

    public int Cnt { get; set; }

    public bool IsCati { get; set; }
}
