using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSampleStatusSummary
{
    public int SurveySid { get; set; }

    public int Its { get; set; }

    public int Cnt { get; set; }

    public int AlertStatus { get; set; }

    public bool IsCati { get; set; }
}
