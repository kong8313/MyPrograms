using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvDialHistoryToInterviewHistory
{
    public long DialHistoryId { get; set; }

    public int InterviewHistoryId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime FinishTime { get; set; }

    public int PersonId { get; set; }
}
