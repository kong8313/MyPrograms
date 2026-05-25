using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvReport
{
    public int RptId { get; set; }

    public int RptTargetClassId { get; set; }

    public string RptName { get; set; }

    public string RptFileName { get; set; }

    public string RptDialogFileName { get; set; }

    public virtual ICollection<BvReportBatch> BvReportBatch { get; set; } = new List<BvReportBatch>();
}
