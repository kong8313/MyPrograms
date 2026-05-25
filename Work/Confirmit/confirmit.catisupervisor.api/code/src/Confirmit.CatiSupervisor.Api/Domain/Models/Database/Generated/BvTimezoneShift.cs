using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvTimezoneShift
{
    public int OwnerSid { get; set; }

    public int ShiftId { get; set; }

    public int TimezoneId { get; set; }

    public int? StartDayOfWeek { get; set; }

    public DateTime StartTime { get; set; }

    public int? FinishDayOfWeek { get; set; }

    public DateTime FinishTime { get; set; }

    public virtual BvTimezone Timezone { get; set; }
}
