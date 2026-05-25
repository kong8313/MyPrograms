using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Monitoring;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class AudioMonitoringQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public AudioMonitoringQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<AudioMonitoringInfo> GetAudioMonitoringSession(int companyId, int interviewerId)
        {
            var query = "SELECT [SupervisorName], [InterviewerSID], [TelephoneNumber], [SessionID], [MonitorMode] " +
                        "FROM dbo.[AudioMonitoring] WHERE InterviewerSID = @InterviewerSID";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstOrDefaultAsync<AudioMonitoringInfo>(query, new { InterviewerSID = interviewerId });
            }
        }
    }
}
