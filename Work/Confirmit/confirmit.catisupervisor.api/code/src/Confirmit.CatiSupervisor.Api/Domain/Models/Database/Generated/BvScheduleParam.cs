using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvScheduleParam
{
    public int ScheduleId { get; set; }

    public int SurveySid { get; set; }

    public int ParamId { get; set; }

    public string Name { get; set; }

    public string Description { get; set; }

    public int Type { get; set; }

    public int Value { get; set; }
}
