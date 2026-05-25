using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvScheduleError
{
    public int Id { get; set; }

    public int ScheduleId { get; set; }

    public int SurveySid { get; set; }

    public int InterviewId { get; set; }

    public DateTime Timestamp { get; set; }

    public string TriggeredBy { get; set; }

    public string ExtendedStatus { get; set; }

    public string RuleNumber { get; set; }

    public string Action { get; set; }

    public string Message { get; set; }

    public bool NotificationSent { get; set; }

    public virtual BvSchedule Schedule { get; set; }
}
