using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport;
using Refit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Clients;

[Headers("Accept: application/json")]
public interface IActiveInterviewerSessions
{
    [Get("/activeinterviewersessions")]
    Task<ApiResponse<ActiveInterviewerSession>> GetActiveInterviewerSession(int interviewerId);
    
    [Get("/activeinterviewersessions")]
    Task<ApiResponse<ActiveInterviewerSession>> GetActiveInterviewerSession(int interviewerId, int companyId);
}
