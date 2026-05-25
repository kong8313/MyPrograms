using System;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.NetCore.Cati.Framework.Common;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class TimeBreaksHistoryQueries : ITimeBreaksHistoryQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public TimeBreaksHistoryQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task StartInterviewerBreakAsync(int companyId, int interviewerId, int callCenterId, int surveyId, int breakTypeId, DialType dialType, int? sessionId)
        {
            var query = "INSERT INTO BvTimeBreaksHistory (InterviewerId, StartTime, CallCenterId, SurveyId, BreakTypeId, DialTypeId, SessionId) VALUES (@InterviewerId, GETUTCDATE(), @CallCenterId, @SurveyId, @BreakTypeId, @DialTypeId, @SessionId)";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query,
                    new {InterviewerId = interviewerId, CalLCenterId = callCenterId, SurveyId = surveyId, BreakTypeId = breakTypeId, DialTypeId = (int)dialType, SessionId = sessionId});
            }
        }

        public async Task FinishInterviewerBreakAsync(int companyId, int interviewerId)
        {
            var query = "EXEC [dbo].[BvSpFinishInterviewerBreak] @InterviewerId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query,
                    new {InterviewerId = interviewerId});
            }
        }

        public async Task<int> GetPersonTotalBreakTime(int companyId, int interviewerId, DateTime startTime, DateTime endTime)
        {
            var query = @"SELECT SUM(
                            CASE 
                                -- Case 1: Break fully within the time period
                                WHEN StartTime >= @StartPeriod AND DATEADD(SECOND, Duration, StartTime) <= @EndPeriod 
                                THEN Duration
                                -- Case 2: Break fully overlaps the period (spans across the entire period)
                                WHEN StartTime < @StartPeriod AND DATEADD(SECOND, Duration, StartTime) > @EndPeriod
                                THEN DATEDIFF(SECOND, @StartPeriod, @EndPeriod)
                                -- Case 3: Break starts before the time period but ends during it (include partial)
                                WHEN StartTime < @StartPeriod AND DATEADD(SECOND, Duration, StartTime) > @StartPeriod 
                                THEN DATEDIFF(SECOND, @StartPeriod, DATEADD(SECOND, Duration, StartTime))
                                -- Case 4: Break starts within the period but ends after it (include partial)
                                WHEN StartTime >= @StartPeriod AND DATEADD(SECOND, Duration, StartTime) > @EndPeriod 
                                THEN DATEDIFF(SECOND, StartTime, @EndPeriod)
                                -- Default case (no overlap)
                                ELSE 0
                            END
                        ) 
                        FROM [BvTimeBreaksHistory]
                        WHERE InterviewerId = @InterviewerId AND (StartTime < @EndPeriod AND DATEADD(SECOND, Duration, StartTime) > @StartPeriod)";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query,
                    new {InterviewerId = interviewerId, EndPeriod = endTime, StartPeriod = startTime});
            }
        }
    }
}