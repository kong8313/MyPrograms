using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvFilters
{
    public int Sid { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public byte AndOrOperator { get; set; }

    public int SurveySid { get; set; }

    public byte Hidden { get; set; }
}
