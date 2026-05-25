using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Models;
using Refit;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    [Headers(@"Accept: application/json")]
    public interface IRespondentsServiceClient
    {
        [Get("/{projectId}/respondents/{id}")]
        Task<ApiResponse<Respondent>> GetRespondent(string projectId, int id,
            [Query]string variable = null, [Query] bool includeSurveyLink = false, [Query] bool includeSurveyLinkAsLink = false,
            [Query] string surveyLinkParams = null, [Query] bool encryptSurveyLinkParams = false);

        [Post("/{projectId}/respondents")]
        Task<ApiResponse<int?>> AddRespondentAsync(string projectId, [Body]Respondent respondent);
    }
}
