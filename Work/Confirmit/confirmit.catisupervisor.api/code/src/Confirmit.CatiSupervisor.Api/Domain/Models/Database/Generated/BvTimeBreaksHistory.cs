using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvTimeBreaksHistory
{
    public int Id { get; set; }

    public DateTime StartTime { get; set; }

    public int InterviewerId { get; set; }

    /// <summary>
    /// Duration is measured in seconds
    /// </summary>
    public int? Duration { get; set; }

    public int CallCenterId { get; set; }

    public int SurveyId { get; set; }

    public int BreakTypeId { get; set; }

    public byte? DialTypeId { get; set; }

    public int? SessionId { get; set; }
}
