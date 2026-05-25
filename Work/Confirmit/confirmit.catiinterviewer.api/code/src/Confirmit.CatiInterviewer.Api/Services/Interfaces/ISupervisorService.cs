using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using SupervisorService;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface ISupervisorService
    {
        Task<bool> ScheduleAsync();
        Task LockPersonBySupervisorAsync(int personId);
        Task ForceCallDeliveryAsync();
        Task<TerminateTaskByPersonResponse> TerminateTaskByPersonAsync(int personSid, CallOutcome? explicitIts);
        Task<GetDialerSupportedFeaturesResponse> GetDialerSupportedFeaturesAsync(int dialerId);
        Task<StartMonitorResponse> StartMonitorAsync(string supervisorName, int interviewerId, string telephoneNumber);
        Task<StopMonitorResponse> StopMonitorAsync(string supervisorName, int interviewerId);
    }
}

namespace SupervisorService
{
    public partial class supervisorServiceClient : ISupervisorService
    {
    }
}