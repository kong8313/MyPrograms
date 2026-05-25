using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvInterviewerPerformance
{
    public int InterviewerId { get; set; }

    public string InterviewerName { get; set; }

    public int SurveyId { get; set; }

    public int TotalInterviewCount { get; set; }

    public int CompletedInterviewCount { get; set; }

    public int CompletedInLastHourCount { get; set; }

    public int InterviewingTime { get; set; }
}
