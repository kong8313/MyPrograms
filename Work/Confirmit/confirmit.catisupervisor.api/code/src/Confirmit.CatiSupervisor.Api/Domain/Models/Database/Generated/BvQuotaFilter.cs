using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvQuotaFilter
{
    public int SurveyId { get; set; }

    public string FieldName { get; set; }

    public virtual BvSurvey Survey { get; set; }
}
