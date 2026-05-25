using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvAppointment
{
    public int SurveySid { get; set; }

    public int InterviewSid { get; set; }

    public DateTime Time { get; set; }

    public DateTime? ExpTime { get; set; }

    public string RespondentName { get; set; }

    public int Id { get; set; }

    public int State { get; set; }

    public string ContactName { get; set; }

    public int BatchId { get; set; }

    public int TempId { get; set; }

    public int? Tzid { get; set; }
}
