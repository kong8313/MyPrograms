using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSurveyQuota
{
    public int SurveyId { get; set; }

    public int QuotaId { get; set; }

    public string Name { get; set; }

    public string TableName { get; set; }

    public string Email { get; set; }

    public int IsFcd { get; set; }

    public bool IsOptimistic { get; set; }

    public string XmlData { get; set; }

    public virtual ICollection<BvSurveyQuotaCell> BvSurveyQuotaCell { get; set; } = new List<BvSurveyQuotaCell>();

    public virtual BvSurvey Survey { get; set; }
}
