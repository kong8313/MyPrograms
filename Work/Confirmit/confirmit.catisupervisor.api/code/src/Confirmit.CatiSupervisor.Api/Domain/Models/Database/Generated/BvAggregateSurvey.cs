using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvAggregateSurvey
{
    public int Sid { get; set; }

    public int ScheduledCallsCount { get; set; }

    public int SuspendedCallsCount { get; set; }

    public int MinutesSpentWorkingOnSurvey { get; set; }

    public virtual BvSurvey SidNavigation { get; set; }
}
