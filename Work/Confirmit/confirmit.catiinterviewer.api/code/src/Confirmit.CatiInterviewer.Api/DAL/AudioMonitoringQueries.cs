using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class AudioMonitoringQueries : IAudioMonitoringQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public AudioMonitoringQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<string> GetAudioMonitoringSessionId(int companyId, int interviewerId)
        {
            var query = "SELECT [SessionID] FROM dbo.[AudioMonitoring] WHERE InterviewerSID = @InterviewerSID";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryFirstOrDefaultAsync<string>(query, new { InterviewerSID = interviewerId });
            }
        }
    }
}