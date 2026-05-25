using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class AudioMonitoring
{
    public string SupervisorName { get; set; }

    public int InterviewerSid { get; set; }

    public string TelephoneNumber { get; set; }

    public string SessionId { get; set; }

    public int MonitorMode { get; set; }
}
