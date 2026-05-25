using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvTzUnPeriodicalShifts
{
    public int ShiftId { get; set; }

    public int TypeId { get; set; }

    public int OwnerId { get; set; }

    public int TzId { get; set; }

    public DateTime StartDt { get; set; }

    public DateTime FinishDt { get; set; }
}
