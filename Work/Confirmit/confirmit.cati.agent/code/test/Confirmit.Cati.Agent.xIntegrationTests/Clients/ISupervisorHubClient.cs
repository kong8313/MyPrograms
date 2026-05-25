using System.Net.Http;
using System.Threading.Tasks;
using Refit;

namespace Confirmit.Cati.Agent.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface ISupervisorHubClient
{
    [Get("/hubsSynchronization?skip=0&take=1000")]
    Task<string> GetSynchronizingHubs();

    [Post("/hubsSynchronization")]
    Task<HttpResponseMessage> AddHubForCatiDataSynchronization(HubSynchronizationDto hubSynchronizationDto);
    
    [Delete("/hubsSynchronization/{hubId}")]
    Task<HttpResponseMessage> RemoveHubFromSynchronization(int hubId);
}

public enum CallHistorySyncType : short
{
    None = 0,
    All = 1,
    OnlySurveysInHub = 2
}

public class HubSynchronizationDto
{
    public int HubId { get; set; }

    public bool ShouldSyncSessions { get; set; } = true;

    public bool ShouldSyncBreaks { get; set; } = true;

    public CallHistorySyncType CallHistorySyncType { get; set; } = CallHistorySyncType.OnlySurveysInHub;
}