using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvHistoryDelta
{
    public int Id { get; set; }

    public int SurveyId { get; set; }

    public int PersonId { get; set; }

    public int Its { get; set; }

    public int LogonTime { get; set; }

    public int WaitingTime { get; set; }

    public DateTime FiredTime { get; set; }
}
