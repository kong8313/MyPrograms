using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvClosedCellHistory
{
    public int Id { get; set; }

    public DateTime ClosingTime { get; set; }

    public int SurveySid { get; set; }

    public int QuotaId { get; set; }

    public int CellId { get; set; }

    public string GeneratedWhereForCell { get; set; }
}
