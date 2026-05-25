using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvQuotaBalancing
{
    public int SurveyId { get; set; }

    public int QuotaId { get; set; }

    public string QuotaName { get; set; }

    public int Priority { get; set; }

    public int PromotionThreshold { get; set; }

    public float PromotionCoefficient { get; set; }

    public virtual BvSurvey Survey { get; set; }
}
