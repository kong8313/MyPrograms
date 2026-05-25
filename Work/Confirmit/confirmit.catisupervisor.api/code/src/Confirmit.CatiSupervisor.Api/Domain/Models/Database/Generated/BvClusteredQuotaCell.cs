using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvClusteredQuotaCell
{
    public int SurveyId { get; set; }

    public int CellId { get; set; }

    public string Name { get; set; }

    public int LiveCount { get; set; }

    public int LiveLimit { get; set; }
}
