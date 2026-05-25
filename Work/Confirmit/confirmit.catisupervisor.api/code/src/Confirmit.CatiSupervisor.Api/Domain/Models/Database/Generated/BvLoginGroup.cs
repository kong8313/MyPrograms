using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvLoginGroup
{
    public int PersonSid { get; set; }

    public int ObjectSid { get; set; }

    public int SurveySid { get; set; }

    public byte DialTypeId { get; set; }
}
