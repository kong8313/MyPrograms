using System.Threading.Tasks;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces
{
    public interface IRecordingService
    {
        Task<int> CreateRecordingRecord(PersonInfo person, CallInfo call, InterviewInfo interview, bool hasAudio);
        Task UpdateRecordingRecord(int companyId, int recordingId, int its);
        Task UpdateLiveMonitoringStateInDb(int companyId, long monitoringSessionId, bool isLiveMonitoringEnabled);
        Task<bool> StopAudioMonitoring(int companyId, int interviewerId);
        Task NotifySupervisorInterviewerLogoutIfNeeded(int companyId, int personId);
        void NotifySupervisorInterviewerLogout(int companyId, long monitoringSessionId);
    }
}