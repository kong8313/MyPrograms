using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class RestViewBreakHistory
{
    public int Id { get; set; }

    public DateTimeOffset? Time { get; set; }

    public string SurveyId { get; set; }

    public int? Duration { get; set; }

    public int InterviewerId { get; set; }

    public int CallCenterId { get; set; }

    public int BreakTypeId { get; set; }

    public bool? IsPaid { get; set; }

    public string BreakTypeName { get; set; }
}
