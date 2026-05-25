using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvReportParam
{
    public int BatchId { get; set; }

    public int ParamId { get; set; }

    public int Val { get; set; }

    public virtual BvReportBatch Batch { get; set; }
}
