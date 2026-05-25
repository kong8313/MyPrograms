using System.ComponentModel;
using Swashbuckle.AspNetCore.Annotations;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api;

/// <summary>
/// Defines the types of call history synchronization available
/// </summary>
public enum CallHistorySyncType : short
{
    /// <summary>
    /// No call history synchronization
    /// </summary>
    None = 0,
    
    /// <summary>
    /// Synchronize all call history
    /// </summary>
    All = 1,
    
    /// <summary>
    /// Synchronize only call history for surveys in the hub
    /// </summary>
    OnlySurveysInHub = 2
}

/// <summary>
/// Contains settings for hub synchronization
/// </summary>
[SwaggerSchema(Title = "Hub Synchronization Settings")]
public class HubSynchronizationDto
{
    /// <summary>
    /// The ID of the hub to synchronize
    /// </summary>
    /// <example>12345</example>
    [SwaggerSchema("The ID of the hub to synchronize", Required = new[] { "HubId" })]
    public int HubId { get; set; }

    /// <summary>
    /// Indicates whether to synchronize interview sessions
    /// </summary>
    [DefaultValue(true)]
    [SwaggerSchema("Indicates whether to synchronize interview sessions")]
    public bool ShouldSyncSessions { get; set; } = true;

    /// <summary>
    /// Indicates whether to synchronize break data
    /// </summary>
    [DefaultValue(true)]
    [SwaggerSchema("Indicates whether to synchronize break data")]
    public bool ShouldSyncBreaks { get; set; } = true;

    /// <summary>
    /// Specifies the type of call history synchronization to use
    /// </summary>
    [DefaultValue(CallHistorySyncType.OnlySurveysInHub)]
    [SwaggerSchema("Specifies the type of call history synchronization to use")]
    public CallHistorySyncType CallHistorySyncType { get; set; } = CallHistorySyncType.OnlySurveysInHub;
}