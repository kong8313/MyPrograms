using System;

namespace Confirmit.Cati.Agent.Domain.Models.Database;

public enum CallHistorySyncType
{
    None = 0,
    All = 1,
    OnlySurveysInHub = 2
}

public class BvHubDataChangeTracking
{
    public int HubId { get; set; } 
    public long LastPublishedCatiChangeTrackingVersion { get; set; } 
    public long LastPublishedSessionsChangeTrackingVersion { get; set; } 
    public DateTime LastPublishedTime { get; set; }
    public bool ShouldSyncSessions { get; set; } 
    public bool ShouldSyncBreaks { get; set; }
    public CallHistorySyncType CallHistorySyncType { get; set; }
    public bool ForceSyncSessions { get; set; }
    public bool ForceSyncBreaks { get; set; }
    public bool ForceSyncCallHistory { get; set; }
}