using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class VLogins
{
    public int Sid { get; set; }

    public byte DialTypeId { get; set; }

    public int SurveySid { get; set; }

    public long? Cnt { get; set; }
}
