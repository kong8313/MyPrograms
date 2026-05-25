using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.State;
using Confirmit.NetCore.Cati.Framework.Common;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class InterviewHistoryQueries : IInterviewHistoryQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public InterviewHistoryQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }


        public async Task<List<SurveyDescription>> GetWorkedOnSurveys(int companyId, int personId, DateTime startDate, DateTime endDate)
        {
            var query = @"
            SELECT DISTINCT [SurveyId], Name, Description
            FROM [BvHistory]
            JOIN BvSurvey ON SID = [SurveyId]
            WHERE [FiredTime] BETWEEN @StartDate AND @EndDate
            AND [RoleID] = 2
            AND  [PersonSID] = @InterviewerId ORDER BY [SurveyId] DESC ";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QueryAsync<SurveyDescription>(query,
                    new {InterviewerId = personId, EndDate = endDate, StartDate = startDate})).ToList();
            }
        }

        public async Task<PersonalPerformanceMetrics> GetPersonalMetricsForInterviewer(int companyId, int persondId, int surveyId, DateTime startDate, DateTime endDate)
        {
            var query = $@"
            SELECT 
                ISNULL(AVG(CASE WHEN ConnectedTime IS NOT NULL AND ConnectedTime != 0 THEN ConnectedTime END), 0) AS AverageCallConnectedTimeInSeconds,
                ISNULL(AVG(CASE WHEN WrapTime IS NOT NULL AND WrapTime != 0 THEN WrapTime END), 0) AS AverageWrapTimeInSeconds,
                COUNT(*) AS CallAttempts,
                COUNT(CASE WHEN ConnectedTime IS NOT NULL AND ConnectedTime > 0 THEN 1 END) AS CallsConnected,
                COUNT(CASE WHEN ITS = {(int)CallOutcome.Refusal} THEN 1 END) AS Refusals,
                COUNT(CASE WHEN ITS = {(int)CallOutcome.Appointment} THEN 1 END) AS AppointmentsMade,
                COUNT(CASE WHEN ITS = {(int)CallOutcome.Completed} THEN 1 END) AS CompletedInterviews,
                ISNULL(SUM(Duration), 0) AS TotalInterviewDurationInSeconds,
                ISNULL(SUM(CASE WHEN ConnectedTime IS NOT NULL THEN ConnectedTime END), 0) AS CallConnectedTimeInSeconds
            FROM 
                dbo.BvHistory
            WHERE 
                FiredTime BETWEEN @StartTime AND @EndTime
                AND RoleId = 2
                AND PersonSID = @InterviewerId
                AND SurveyId = @SurveyId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleAsync<PersonalPerformanceMetrics>(query,
                    new {InterviewerId = persondId, EndTime = endDate, StartTime = startDate, SurveyId = surveyId});
            }
        }

        public async Task<int> InsertAsync(int companyId, InterviewHistory interviewHistory, DialHistory[] dialHistories, int? sessionId)
        {
            const string query = @"
                INSERT dbo.[BvHistory] (
                    SurveyId,
                    TelephoneNumber,
                    FiredTime,
                    InterviewId,
                    ITS,
                    AppointmentID,
                    WaitingTime,
                    ConfirmitDuration,
                    Duration,
                    BatchId,
                    PersonSID,
                    RoleID,
                    CallCenterID,
                    OpenEndReviewDuration,
                    LinkedInterviewSessionId,
                    DisplayTime,
                    PreviewTime,
                    ConnectedTime,
                    WrapTime,
                    DialTypeId,
		            CallAttemptNumber,
                    SessionId,
                    Custom1,
                    Custom2,
                    Custom3,
                    Custom4,
                    Custom5
                )
                VALUES (
                    @SurveyId,
                    @TelephoneNumber,
                    @FiredTime,
                    @InterviewId,
                    @ITS,
                    @AppointmentID,
                    @WaitingTime,
                    @ConfirmitDuration,
                    @Duration,
                    @BatchId,
                    @PersonSID,
                    @RoleID,
                    @CallCenterID,
                    @OpenEndReviewDuration,
                    @LinkedInterviewSessionId,
                    @DisplayTime,
                    @PreviewTime,
                    @ConnectedTime,
                    @WrapTime,
                    @DialType,
		            @CallAttemptNumber,
                    @SessionId,
                    @Custom1,
                    @Custom2,
                    @Custom3,
                    @Custom4,
                    @Custom5
                )
                SELECT SCOPE_IDENTITY()";

            const string dialQuery = @"
                INSERT INTO [dbo].[BvDialHistoryToInterviewHistory]
                       ([DialHistoryId]
                       ,[InterviewHistoryId]
                       ,[StartTime]
                       ,[FinishTime]
                       ,[PersonId])
                 VALUES
                       (@DialHistoryId
                       ,@InterviewHistoryId
                       ,@StartTime
                       ,@FinishTime
                       ,@PersonId)";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var interviewHistoryId = await connection.ExecuteScalarAsync<int>(query, new
                {
                    interviewHistory.SurveyId,
                    interviewHistory.TelephoneNumber,
                    interviewHistory.FiredTime,
                    interviewHistory.InterviewId,
                    interviewHistory.ITS,
                    interviewHistory.AppointmentID,
                    interviewHistory.WaitingTime,
                    interviewHistory.ConfirmitDuration,
                    interviewHistory.Duration,
                    interviewHistory.BatchId,
                    interviewHistory.PersonSID,
                    interviewHistory.RoleID,
                    interviewHistory.CallCenterID,
                    interviewHistory.OpenEndReviewDuration,
                    interviewHistory.LinkedInterviewSessionId,
                    interviewHistory.DisplayTime,
                    interviewHistory.PreviewTime,
                    interviewHistory.ConnectedTime,
                    interviewHistory.WrapTime,
                    interviewHistory.DialType,
                    interviewHistory.CallAttemptNumber,
                    sessionId,
                    interviewHistory.Custom1,
                    interviewHistory.Custom2,
                    interviewHistory.Custom3,
                    interviewHistory.Custom4,
                    interviewHistory.Custom5,
                });

                foreach (var dialHistory in dialHistories)
                {
                    await connection.ExecuteAsync(dialQuery, new
                    {
                        DialHistoryId = dialHistory.DialId,
                        InterviewHistoryId = interviewHistoryId,
                        StartTime = dialHistory.StartTime,
                        FinishTime = dialHistory.FinishTime,
                        PersonId = interviewHistory.PersonSID,
                    });

                }
                return interviewHistoryId;
            }
        }

    }
}
