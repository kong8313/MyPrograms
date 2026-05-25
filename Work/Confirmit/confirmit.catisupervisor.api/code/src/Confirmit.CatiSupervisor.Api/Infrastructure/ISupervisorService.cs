using Confirmit.CatiSupervisor.Api.Infrastructure;
using MultimodeSupervisorService;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Infrastructure
{
    public interface ISupervisorService
    {
        Task CloseSurveyAsync(int sid);
        Task OpenSurveyAsync(int sid);
        Task ConfigureInboundDdiNumbersAsync(int dialerId);
        Task<CreateOrUpdatePersonResponse> CreateOrUpdatePersonAsync(int callCenterId, int personSid, string name, string description, string password, AgentTaskChoiceMode mode, PersonAssignmentListMode assignmentListMode, System.Nullable<TaskChoicePermissions> permissions, int[] parentGroups, System.Nullable<int> autoSurveyId, int callGroupId, string location, DialType dialType, AgentType agentType, bool enableSoftphoneIntegration);
        Task<bool> EnableDialerAsync(int dialerId);
        Task<bool> DisableDialerAsync(int dialerId);
        Task<TerminateTaskByPersonResponse> TerminateTaskByPersonAsync(int personSid, CallOutcome? explicitIts);
        Task<StopMonitorResponse> StopMonitorAsync(string supervisorName, int interviewerId);
        Task<StartMonitorResponse> StartMonitorAsync(string supervisorName, int interviewerId, string telephoneNumber);
        Task<SetLiveMonitoringModeResponse> SetLiveMonitoringModeAsync(string supervisorName, int interviewerId, MonitorMode monitorMode);
        Task<GetDialerSupportedFeaturesResponse> GetDialerSupportedFeaturesAsync(int dialerId);
        Task<GetAudioFileResponse> GetAudioFileAsync(int dialerId, string audioUrl);
        Task<GetAudioIdentitiesResponse> GetAudioIdentitiesAsync(long recordId);
        Task LaunchScheduleAsync(int scheduleSid);
        Task ShutdownSurveyAsync(int surveySid);
        Task<SetDialerSurveyParametersResponse> SetDialerSurveyParametersAsync(int surveySid, DialerParameter[] parameters);
    }
}

namespace MultimodeSupervisorService
{
    public partial class supervisorServiceClient : ISupervisorService
    {
    }
}