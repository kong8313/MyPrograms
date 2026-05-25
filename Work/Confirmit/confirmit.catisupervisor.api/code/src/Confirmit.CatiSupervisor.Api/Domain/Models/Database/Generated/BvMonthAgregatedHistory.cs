using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvMonthAgregatedHistory
{
    public int SurveyId { get; set; }

    public int PersonId { get; set; }

    public int Its { get; set; }

    public int LogonTime { get; set; }

    public int WaitingTime { get; set; }

    public int DailingsCount { get; set; }

    public DateTime StartTime { get; set; }
}
