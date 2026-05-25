using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSchedulingScriptLog
{
    public int Id { get; set; }

    public int ScheduleId { get; set; }

    public int SurveySid { get; set; }

    public int InterviewId { get; set; }

    public DateTime Timestamp { get; set; }

    public string LogMessages { get; set; }
}
