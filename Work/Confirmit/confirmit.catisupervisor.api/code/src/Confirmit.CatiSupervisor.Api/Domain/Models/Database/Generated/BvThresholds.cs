using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvThresholds
{
    public int ObjectSid { get; set; }

    public int ThresholdsTypeId { get; set; }

    public int Amber { get; set; }

    public int Red { get; set; }

    public virtual BvThresholdTypes ThresholdsType { get; set; }
}
