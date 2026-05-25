using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryAudioMonitoringQueries: IAudioMonitoringQueries
    {
        public string MonitoringSessionId { get; set; } = "";
        public Task<string> GetAudioMonitoringSessionId(int companyId, int interviewerId)
        {
            return Task.FromResult(MonitoringSessionId);
        }
    }
}
