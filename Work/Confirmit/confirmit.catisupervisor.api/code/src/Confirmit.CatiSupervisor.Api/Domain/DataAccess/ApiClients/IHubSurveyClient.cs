using System;
using System.ComponentModel.DataAnnotations;
using System.Net.Http;
using System.Threading.Tasks;
using Refit;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;

[Headers("Accept: application/json")]
public interface IHubSurveyClient
{
    [Post("/hubs/{hubId}/cati-call-history")]
    Task<HttpResponseMessage> AddCatiCallHistory([AliasAs("hubId")] int hubId, [Body] AddCatiCallHistoryResource currentInterviewStatus);

    [Get("/hubs/{hubId}/cati-call-history")]
    Task<ApiResponse<CatiCallHistoryResource>> GetCatiCallHistory([AliasAs("hubId")] int hubId);

    [Delete("/hubs/{hubId}/cati-call-history")]
    Task<HttpResponseMessage> DeleteCatiCallHistory(int hubId);
}

public class AddCatiCallHistoryResource
{
    /// <summary>
    /// A single-line descriptive name of the dataset
    /// </summary>
    public string Name { get; set; }
    /// <summary>
    /// This will be the public name unless it's already used. If already used, a suffix is added. Check response
    /// to see actual public name
    /// </summary>
    public string BasePublicName { get; set; }    /// <summary>
    /// Task definition ID
    /// </summary>
    public int TaskDefinitionId { get; set; }
}

public class CatiCallHistoryResource
{
    /// <summary>
    /// Hub ID
    /// </summary>
    [Key]
    public long HubId { get; set; }
    /// <summary>
    /// Source (dataset) Id. This is the unique stable identifier of a dataset within a hub. It is always
    /// on the for sN, where N is a number. E.g. s23
    /// </summary>
    public string SourceId { get; set; }
    /// <summary>
    /// This is the public name (alias) that the user can later change. Used e.g. for references from Studio.
    /// </summary>
    public string PublicName { get; set; }
    /// <summary>
    /// Will be on form "ur:confirmit:caticallhistory:N where N is the hub company ID at the time the dataset was added.
    /// </summary>
    public string OriginUrn { get; set; }
    /// <summary>
    /// Descriptive name of the dataset.
    /// </summary>
    public string Name { get; set; }
    /// <summary>
    /// Timestamp for when the dataset was created
    /// </summary>
    public DateTimeOffset Created { get; set; }
    /// <summary>
    /// Timestamp for when the dataset was last loaded to hub mart.
    /// </summary>
    public DateTimeOffset? LastHubMartLoad { get; set; }

    /// <summary>
    /// Task definition id
    /// </summary>
    public int TaskDefinitionId { get; set; }
}