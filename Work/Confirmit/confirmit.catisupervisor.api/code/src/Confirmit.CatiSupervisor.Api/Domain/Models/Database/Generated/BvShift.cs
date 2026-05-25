using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvShift
{
    public int OwnerSid { get; set; }

    public int Id { get; set; }

    public int CycleType { get; set; }

    public int? StartDayOfWeek { get; set; }

    public DateTime StartTime { get; set; }

    public int? FinishDayOfWeek { get; set; }

    public DateTime FinishTime { get; set; }

    public int ShiftTypeId { get; set; }
}
