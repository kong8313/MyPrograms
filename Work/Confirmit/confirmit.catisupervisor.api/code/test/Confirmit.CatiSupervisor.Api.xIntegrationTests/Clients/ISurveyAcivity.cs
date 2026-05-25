using System.Threading.Tasks;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface ISurveyActivityClient
{
    [Get("/surveys/{projectId}/activeinterviewers/count")]
    Task<int> GetActiveInterviewersCount(string projectId);
}