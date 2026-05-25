using Swashbuckle.AspNetCore.Annotations;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api;

/// <summary>
/// Represents a hub that is not currently configured for CATI data synchronization
/// </summary>
[SwaggerSchema(Title = "Not Synchronized Hub")]
public class NotSynchronizedHubDto
{
    /// <summary>
    /// The name of the hub
    /// </summary>
    /// <example>EMEA Marketing</example>
    [SwaggerSchema("The name of the hub")]
    public string HubName { get; set; }

    /// <summary>
    /// The unique identifier of the hub
    /// </summary>
    /// <example>67890</example>
    [SwaggerSchema("The unique identifier of the hub")]
    public long HubId { get; set; }
}