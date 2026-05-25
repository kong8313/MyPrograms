using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.Annotations;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api;

/// <summary>
/// Represents a hub that is configured for CATI data synchronization
/// </summary>
[SwaggerSchema(Title = "Synchronized Hub")]
public class SynchronizedHubDto
{
    /// <summary>
    /// The unique identifier of the hub
    /// </summary>
    /// <example>12345</example>
    [Key]
    [Required]
    [SwaggerSchema("The unique identifier of the hub")]
    public int HubId { get; set; }

    /// <summary>
    /// The name of the hub
    /// </summary>
    /// <example>North America Sales</example>
    [Required]
    [SwaggerSchema("The name of the hub")]
    public string HubName { get; set; }

    /// <summary>
    /// Indicates whether interview sessions should be synchronized for this hub
    /// </summary>
    [DefaultValue(true)]
    [SwaggerSchema("Indicates whether interview sessions should be synchronized")]
    public bool ShouldSyncSessions { get; set; } = true;

    /// <summary>
    /// Indicates whether break data should be synchronized for this hub
    /// </summary>
    [DefaultValue(true)]
    [SwaggerSchema("Indicates whether break data should be synchronized")]
    public bool ShouldSyncBreaks { get; set; } = true;

    /// <summary>
    /// Specifies the type of call history synchronization to use
    /// </summary>
    [DefaultValue(CallHistorySyncType.OnlySurveysInHub)]
    [SwaggerSchema("Specifies the type of call history synchronization to use")]
    public CallHistorySyncType CallHistorySyncType { get; set; } = CallHistorySyncType.OnlySurveysInHub;

    /// <summary>
    /// The last change tracking version for CATI data that was published
    /// </summary>
    [SwaggerSchema("The last change tracking version for CATI data that was published")]
    public long LastPublishedCatiChangeTrackingVersion { get; set; }

    /// <summary>
    /// The last change tracking version for session data that was published
    /// </summary>
    [SwaggerSchema("The last change tracking version for session data that was published")]
    public long LastPublishedSessionsChangeTrackingVersion { get; set; }

    /// <summary>
    /// The timestamp when the data was last published
    /// </summary>
    [SwaggerSchema("The timestamp when the data was last published")]
    public DateTime LastPublishedTime { get; set; }

    /// <summary>
    /// If true, forces synchronization of session data on the next sync cycle
    /// </summary>
    [DefaultValue(false)]
    [SwaggerSchema("Forces synchronization of session data on the next sync cycle")]
    public bool ForceSyncSessions { get; set; }

    /// <summary>
    /// If true, forces synchronization of break data on the next sync cycle
    /// </summary>
    [DefaultValue(false)]
    [SwaggerSchema("Forces synchronization of break data on the next sync cycle")]
    public bool ForceSyncBreaks { get; set; }

    /// <summary>
    /// If true, forces synchronization of call history on the next sync cycle
    /// </summary>
    [DefaultValue(false)]
    [SwaggerSchema("Forces synchronization of call history on the next sync cycle")]
    public bool ForceSyncCallHistory { get; set; }

    /// <summary>
    /// The retention period in days for synchronized data (null means no expiration)
    /// </summary>
    /// <example>90</example>
    [Range(1, 3660)]
    [SwaggerSchema("The retention period in days for synchronized data (null means no expiration)")]
    public int? RetentionPeriod { get; set; }

    /// <summary>
    /// The total size of the hub data in bytes
    /// </summary>
    [SwaggerSchema("The total size of the hub data in bytes")]
    public long HubSize { get; set; }
    
    /// <summary>
    /// If true, user can not edit or remove this hub and sees a generic name
    /// </summary>
    [DefaultValue(false)]
    [SwaggerSchema("If true, user can not edit or remove this hub and sees a generic name")]
    public bool IsDisabledForUser { get; set; }
}