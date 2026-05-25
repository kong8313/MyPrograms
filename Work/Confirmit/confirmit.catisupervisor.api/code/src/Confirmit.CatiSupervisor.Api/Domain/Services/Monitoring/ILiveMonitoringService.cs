using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public interface ILiveMonitoringService
    {
        Task<bool> IsLiveMonitoringEnabled(int companyId, InterviewerActivityData interviewerActivityData);
    }
}