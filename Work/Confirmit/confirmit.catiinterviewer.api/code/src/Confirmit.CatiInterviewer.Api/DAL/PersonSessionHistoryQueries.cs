using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.NetCore.Cati.Framework.Common;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class PersonSessionHistoryQueries : IPersonSessionHistoryQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public PersonSessionHistoryQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<int> InsertStartSessionAsync(int companyId, int callCenterId, int interviewerId, DialType dialType, string interviewerName)
        {
            var query =
                @"INSERT INTO CatiInterviewerSessionHistory( CompanyId, CallCenterId, InterviewerId, LoginTime, DialTypeID, InterviewerName) 
                VALUES( @CompanyId, @CallCenterId, @InterviewerId, GETUTCDATE(), @DialType, @InterviewerName )
              SELECT CAST( SCOPE_IDENTITY() AS INT )";

            using (var connection = _sqlConnectionProvider.ConfirmlogConnection)
            {
                return await connection.QuerySingleOrDefaultAsync<int>(query, new
                {
                    CompanyId = companyId,
                    CallCenterId = callCenterId,
                    InterviewerId = interviewerId,
                    DialType = dialType,
                    InterviewerName = interviewerName
                });
            }
        }

        public async Task InsertStopSessionAsync(int sessionId)
        {
            var query =
                @"UPDATE CatiInterviewerSessionHistory SET LogoutTime = GETUTCDATE() WHERE SessionId = @SessionId";

            using (var connection = _sqlConnectionProvider.ConfirmlogConnection)
            {
                await connection.ExecuteAsync(query, new { SessionId = sessionId });
            }
        }

        public async Task<int> GetLogonTime(int companyId, DateTime startDate, DateTime endDate, int personId)
        {
            var sql = @"
WITH FilteredSessions AS (
    SELECT *
    FROM CatiInterviewerSessionHistory WITH (NOLOCK)
    WHERE 
        CompanyId = @CompanyId AND
        InterviewerId = @PersonId AND
        LoginTime < @EndDateTime AND 
        ISNULL(LogoutTime, GETUTCDATE()) >= @StartDateTime
),
LatestNullLogoutSession AS (
    SELECT TOP 1 *
    FROM FilteredSessions
    WHERE LogoutTime IS NULL
    ORDER BY LoginTime DESC
),
ValidSessions AS (
    SELECT * FROM FilteredSessions WHERE LogoutTime IS NOT NULL
    UNION ALL
    SELECT * FROM LatestNullLogoutSession
)
SELECT 
    SUM(
        DATEDIFF(
            SECOND, 
            IIF(LoginTime >= @StartDateTime, LoginTime, @StartDateTime), 
            IIF(
                ISNULL(LogoutTime, GETUTCDATE()) <= @EndDateTime, 
                ISNULL(LogoutTime, GETUTCDATE()), 
                @EndDateTime
            )
        )
    )
FROM ValidSessions
WHERE DATEDIFF(HOUR, LoginTime, GETUTCDATE()) < 24";

            using (var connection = _sqlConnectionProvider.ConfirmlogReadOnlyConnection)
            {
                return await connection.ExecuteScalarAsync<int>(sql, new { CompanyId = companyId, PersonId = personId, EndDateTime = endDate, StartDateTime = startDate });
            }
        }
    }
}