using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvScheduledEmailReports
{
    public int ReportType { get; set; }

    public DateTime? LastSent { get; set; }
}
