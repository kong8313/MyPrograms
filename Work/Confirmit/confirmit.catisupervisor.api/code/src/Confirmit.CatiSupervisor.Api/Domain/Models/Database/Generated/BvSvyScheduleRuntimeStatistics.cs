using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSvyScheduleRuntimeStatistics
{
    public int SurveyId { get; set; }

    public int ShiftTypeId { get; set; }

    public int ExplicitSid { get; set; }

    public int TotalCount { get; set; }

    public int FreeCount { get; set; }
}
