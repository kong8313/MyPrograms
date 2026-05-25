using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class RestViewCallHistory
{
    public int Id { get; set; }

    public DateTimeOffset? Time { get; set; }

    public string SurveyId { get; set; }

    public int? InterviewId { get; set; }

    public int? InterviewerId { get; set; }

    public string TelephoneNumber { get; set; }

    public short? ExtendedStatus { get; set; }

    public int? Duration { get; set; }

    public int? WaitingTime { get; set; }

    public int CallCenterId { get; set; }
}
