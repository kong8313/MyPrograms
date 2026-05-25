using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvCallGroupCondition
{
    public int CallGroupId { get; set; }

    public int ConditionValue { get; set; }

    public int ConditionPriority { get; set; }

    public byte[] RotatePriority { get; set; }
}
