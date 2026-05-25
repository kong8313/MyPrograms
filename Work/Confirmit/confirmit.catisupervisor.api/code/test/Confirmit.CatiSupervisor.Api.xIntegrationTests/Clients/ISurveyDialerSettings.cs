using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface ISurveyDialerSettings
{
    [Get("/surveys/{projectId}/dialersettings")]
    Task<SurveyDialerSettings> GetDialerSettings(string projectId);

    [Patch("/surveys/{projectId}/dialersettings")]
    Task<IApiResponse> PatchDialerSettings(string projectId, [Body] PatchSurveyDialerSettings patchSurveyDialerSettings);

    [Delete("/surveys/{projectId}/dialersettings")]
    Task<IApiResponse> ResetDialerParameters(string projectId);
}