using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public interface IAudioMonitoringQueries
    {
        Task<string> GetAudioMonitoringSessionId(int companyId, int interviewerId);
    }
}