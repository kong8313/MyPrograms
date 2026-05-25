using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvPersonMonitoringLastId
{
    public int PersonSid { get; set; }

    public long MonitoringSessionId { get; set; }

    public long LastSentId { get; set; }

    public virtual BvPersonMonitoring PersonS { get; set; }
}
