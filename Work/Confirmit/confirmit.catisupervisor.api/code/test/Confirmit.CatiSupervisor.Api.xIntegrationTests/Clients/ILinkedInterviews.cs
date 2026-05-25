using System.Net.Http;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface ILinkedInterviews
{
    [Get("/service/linkedinterview")]
    Task<ApiResponse<Interview[]>> GetLinkedInterviews(int interviewerId);
    
    [Get("/service/linkedinterview")]
    Task<ApiResponse<Interview[]>> GetLinkedInterviews(int companyId, int interviewerId);
    
    [Post("/service/linkedinterview/nexttoprevious")]
    Task<HttpResponseMessage> SetNextLinkedInterviewToPrevious(int companyId, int interviewerId);
    
    [Post("/service/linkedinterview/next")]
    Task<HttpResponseMessage> SetNextLinkedInterview(string projectId, int interviewId, int companyId, int interviewerId);
}
