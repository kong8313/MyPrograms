using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common.Enums;
using Confirmit.CatiInterviewer.Api.Common.Models;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Refit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks;

public class MemorySurveyLinksClient: ISurveyLinksClient
{
    public Task<ApiResponse<SurveyLink>> GetLinkByTypeAsync(string projectId, SurveyLinkType? linkType, SurveyLinkParameters parameters = null)
    {
        return Task.FromResult(new ApiResponse<SurveyLink>(new HttpResponseMessage(HttpStatusCode.OK), new SurveyLink(){Url = "http://cati-link-from-api.com"}, null!));
    }
}