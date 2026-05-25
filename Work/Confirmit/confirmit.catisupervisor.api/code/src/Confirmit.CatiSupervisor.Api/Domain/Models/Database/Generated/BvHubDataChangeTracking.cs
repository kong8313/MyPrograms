using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvHubDataChangeTracking
{
    public int HubId { get; set; }

    public long LastPublishedCatiChangeTrackingVersion { get; set; }

    public long LastPublishedSessionsChangeTrackingVersion { get; set; }

    public DateTime LastPublishedTime { get; set; }

    public bool ShouldSyncSessions { get; set; }

    public bool ShouldSyncBreaks { get; set; }

    public short CallHistorySyncType { get; set; }

    public bool ForceSyncSessions { get; set; }

    public bool ForceSyncBreaks { get; set; }

    public bool ForceSyncCallHistory { get; set; }
}
