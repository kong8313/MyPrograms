using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvReportBatch
{
    public int Id { get; set; }

    public int PersonSid { get; set; }

    public int ReportId { get; set; }

    public DateTime TimeCreated { get; set; }

    public virtual BvReport Report { get; set; }
}
