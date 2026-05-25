using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvPersonMonitoring
{
    public int PersonSid { get; set; }

    public string SupervisorName { get; set; }

    public long MonitoringSessionId { get; set; }

    public string TelephoneNumber { get; set; }

    public bool IsWebMonitoring { get; set; }

    public bool IsLiveMonitoringEnabled { get; set; }

    public virtual ICollection<BvPersonMonitoringEvents> BvPersonMonitoringEvents { get; set; } = new List<BvPersonMonitoringEvents>();

    public virtual BvPersonMonitoringLastId BvPersonMonitoringLastId { get; set; }

    public virtual BvPerson PersonS { get; set; }
}
