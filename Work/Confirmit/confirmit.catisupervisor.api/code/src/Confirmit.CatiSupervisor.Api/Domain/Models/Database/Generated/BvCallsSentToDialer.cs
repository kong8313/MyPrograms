using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvCallsSentToDialer
{
    public DateTime Time { get; set; }

    public int SurveySid { get; set; }

    public int ExplicitSid { get; set; }

    public int CallsCount { get; set; }
}
