using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvPromotionHistory
{
    public int Id { get; set; }

    public int SurveyId { get; set; }

    public DateTime FiredTime { get; set; }

    public int CallsToPromoteCount { get; set; }

    public int PromotedCallsCount { get; set; }

    public int CellId { get; set; }

    public string CellInfo { get; set; }

    public string QuotaName { get; set; }
}
