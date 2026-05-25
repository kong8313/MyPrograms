using System.Threading.Tasks;
using Refit;

namespace SurveysCleaner.Refit
{
    public interface ICatiSupervisorClient
    {
        [Delete("/surveys/{projectId}/open")]
        [Headers("Authorization: Bearer")]
        Task CloseSurveyAsync([AliasAs("projectId")] string projectId);
    }
}
