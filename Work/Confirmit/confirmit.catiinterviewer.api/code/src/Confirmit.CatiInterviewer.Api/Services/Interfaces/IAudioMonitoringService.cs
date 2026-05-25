using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.Services.Interfaces
{
    public interface IAudioMonitoringService
    {
        Task StopAudioMonitoring(int companyId, string supervisorName, int interviewerId);
        Task<bool> DoesAudioSessionExist(int companyId, int interviewerId);
    }
}