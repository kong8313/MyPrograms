using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSearchableFieldsOrdered
{
    public int SurveyId { get; set; }

    public string FieldName { get; set; }

    public bool IsSystem { get; set; }

    public bool IsEnabled { get; set; }

    public int OrderNumber { get; set; }

    public virtual BvSurvey Survey { get; set; }
}
