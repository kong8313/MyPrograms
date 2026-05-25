using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSurveyQuotaCell
{
    public int SurveyId { get; set; }

    public int QuotaId { get; set; }

    public int CellId { get; set; }

    public int Counter { get; set; }

    public int Limit { get; set; }

    public int LiveCounter { get; set; }

    public int LiveLimit { get; set; }

    public bool IsDisabled { get; set; }

    public bool IsOpen { get; set; }

    public string XmlData { get; set; }

    public virtual ICollection<BvInterviewQuotaCell> BvInterviewQuotaCell { get; set; } = new List<BvInterviewQuotaCell>();

    public virtual BvSurveyQuota BvSurveyQuota { get; set; }
}
