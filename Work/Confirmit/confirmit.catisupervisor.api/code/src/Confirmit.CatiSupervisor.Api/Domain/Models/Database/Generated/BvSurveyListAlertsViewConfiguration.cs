using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSurveyListAlertsViewConfiguration
{
    public int UpdatingTime { get; set; }

    public DateTime? LastCall { get; set; }

    public int SyncUpdatingTime { get; set; }

    public DateTime? SyncLastCall { get; set; }

    public int IdlePeriodMaxCountOfChecks { get; set; }

    public int IdlePeriodCheckCounter { get; set; }

    public int IdlePeriodMaxSeconds { get; set; }
}
