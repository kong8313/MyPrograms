using System.Net.Http;
using System.Threading.Tasks;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients
{
    [Headers("Accept: application/json")]
    public interface ITrustedInterviewers
    {
        [Get("/service/interviewers/{id}/parentgroups")]
        Task<ApiResponse<string[]>> GetParentGroups(int id);
        
        [Get("/service/interviewers/{id}/parentgroups")]
        Task<ApiResponse<string[]>> GetParentGroups(int id, int companyId);
        
        [Put("/service/interviewers/{id}/activequestion")]
        Task<HttpResponseMessage> UpdateActiveQuestion(int id, int companyId, string projectId, string questionId);
    }
}