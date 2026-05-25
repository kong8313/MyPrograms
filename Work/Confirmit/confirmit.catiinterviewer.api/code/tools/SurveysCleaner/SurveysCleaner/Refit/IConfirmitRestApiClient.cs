using System.Threading;
using System.Threading.Tasks;
using Confirmit.NetCore.SurveyDesign.Sdk.Models;
using Refit;

namespace SurveysCleaner.Refit
{
    [Headers(@"Accept: application/json")]
    public interface IConfirmitRestApiClient
    {
        [Headers("Authorization: Bearer")]
        [Get("/projects?$filter=(startswith(tolower(Name),%20tolower('CATI+Test+survey+Tag'))%20eq%20true)")]
        Task<SurveyListItem[]> GetCatiTestSurveys(CancellationToken cancellationToken);

        [Delete("/projects/{projectId}")]
        [Headers("Authorization: Bearer")]
        Task<SurveyListItem[]> HardDeleteSurvey(string projectId, CancellationToken cancellationToken);
    }
}