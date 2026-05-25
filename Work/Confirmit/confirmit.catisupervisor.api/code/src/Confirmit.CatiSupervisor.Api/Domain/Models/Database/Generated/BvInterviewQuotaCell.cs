using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvInterviewQuotaCell
{
    public int SurveyId { get; set; }

    public int InterviewId { get; set; }

    public int QuotaId { get; set; }

    public int CellId { get; set; }

    public virtual BvInterview BvInterview { get; set; }

    public virtual BvSurveyQuotaCell BvSurveyQuotaCell { get; set; }
}
