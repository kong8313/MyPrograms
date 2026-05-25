using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Enums;
using Confirmit.CatiInterviewer.Api.Common.Models;
using Refit;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    [Headers(@"Accept: application/json")]
    public interface ISurveyLinksClient
    {
        [Get("/{projectId}/{linkType}")]
        Task<ApiResponse<SurveyLink>> GetLinkByTypeAsync(string projectId, SurveyLinkType? linkType,
            [Query] SurveyLinkParameters parameters = null);
    }
}
