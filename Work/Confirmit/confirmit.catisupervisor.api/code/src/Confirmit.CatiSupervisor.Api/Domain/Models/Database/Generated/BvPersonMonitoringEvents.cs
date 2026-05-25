using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvPersonMonitoringEvents
{
    public long Id { get; set; }

    public int PersonSid { get; set; }

    public long MonitoringSessionId { get; set; }

    public DateTime TimeStamp { get; set; }

    public int MessageType { get; set; }

    public byte[] EventObject { get; set; }

    public virtual BvPersonMonitoring PersonS { get; set; }
}
