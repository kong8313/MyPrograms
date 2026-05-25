using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSvyScheduleRuntimeStatisticsDelta
{
    public int SurveyId { get; set; }

    public int ShiftTypeId { get; set; }

    public int ExplicitSid { get; set; }

    public int CallState { get; set; }

    public int CountDelta { get; set; }
}
