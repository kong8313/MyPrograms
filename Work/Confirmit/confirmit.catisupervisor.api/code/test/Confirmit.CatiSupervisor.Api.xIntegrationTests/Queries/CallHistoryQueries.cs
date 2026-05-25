using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Queries;

public class CallHistoryQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public CallHistoryQueries()
    {
        _sqlConnectionProvider = new SqlConnectionProvider();
    }

    public async Task<int> Add(int companyId, int surveyId, int interviewId, int personId, DateTime startTime, int duration,
        string phoneNumber, CallOutcome extendedStatus, int waitingTime = 0, int reviewTime = 0, int previewTime = 0, int connectedTime = 0,
        int wrapTime = 0, int callAttemptNumber = 0, string dialTypeId = "", int callCenterId = 1, List<BvDialHistory> dialHistories = null,
        string custom1 = "custom1", string custom2 = "custom2", string custom3 = "custom3", string custom4 = "custom4", string custom5 = "custom5")
    {
        var query = $@"
                INSERT INTO BvHistory
                (
                    [SurveyId],
                    [TelephoneNumber],
                    [FiredTime],
                    [InterviewId],
                    [ITS],
                    [AppointmentID],
                    [WaitingTime],
                    [ConfirmitDuration],
                    [Duration],
                    [BatchId],
                    [PersonSID],
                    [RoleID],
                    [CallCenterID],
                    [OpenEndReviewDuration],
                    [PreviewTime],
                    [ConnectedTime],
                    [WrapTime],
                    [LinkedInterviewSessionId],
                    [DisplayTime]
                    {(string.IsNullOrEmpty(dialTypeId) ? "" : ",[DialTypeId]")},
                    [CallAttemptNumber],
                    [Custom1],
                    [Custom2],
                    [Custom3],
                    [Custom4],
                    [Custom5]
                )
                VALUES
                (
                    @Surveysid,
                    @PhoneNumber,
                    @EndTime,
                    @InterviewId,
                    @ExtendedStatus,
                    NULL,
                    @WaitingTime,
                    0,
                    @Duration,
                    0,
                    @PersonSID,
                    2,
                    @CallCenterId,
                    @ReviewTime,
                    @PreviewTime,
                    @ConnectedTime,
                    @WrapTime,
                    NULL,
                    NULL
                    {(string.IsNullOrEmpty(dialTypeId) ? "" : ", @DialTypeId")},
                    @CallAttemptNumber,
                    @Custom1,
                    @Custom2,
                    @Custom3,
                    @Custom4,
                    @Custom5
                );
                SELECT SCOPE_IDENTITY();";

        using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        var interviewHistoryId = await connection.ExecuteScalarAsync<int>(query, new {
            PersonSID = personId,
            Surveysid = surveyId,
            EndTime = startTime.AddSeconds(duration),
            InterviewId = interviewId,
            Duration = duration,
            PhoneNumber = phoneNumber,
            ExtendedStatus = (int)extendedStatus,
            WaitingTime = waitingTime,
            ReviewTime = reviewTime,
            PreviewTime = previewTime,
            ConnectedTime = connectedTime,
            WrapTime = wrapTime,
            DialTypeId = dialTypeId,
            CallAttemptNumber = callAttemptNumber,
            CallCenterId = callCenterId,
            Custom1 = custom1,
            Custom2 = custom2,
            Custom3 = custom3,
            Custom4 = custom4,
            Custom5 = custom5
        });

        const string dialQuery = @"
                DECLARE @DialId BIGINT = NEXT VALUE FOR [dbo].[BvDialIdSequence];                

                INSERT INTO BvDialHistory( Id, Type, DialerId, DialerTelephoneNumber, RespondentTelephoneNumber, InboundCallId, InitialSurveyId, CallCompleteStatus, StartTime, AnswerTime, FinishTime, JsonCallOutcomeMetadata, RingTime, DialerCallerId, DialerCallOutcome)
		        Values (@DialId, 0, 1, '123', @phoneNumber, 0, @surveyId, 4, @StartTime, NULL, @FinishTime, @JsonCallOutcomeMetadata, @RingTime, @DialerCallerId, @DialerCallOutcome);

                INSERT INTO [dbo].[BvDialHistoryToInterviewHistory]
                       ([DialHistoryId]
                       ,[InterviewHistoryId]
                       ,[StartTime]
                       ,[FinishTime]
                       ,[PersonId])
                 VALUES
                       (@DialId
                       ,@interviewHistoryId
                       ,@StartTime
                       ,@FinishTime
                       ,@personId);";

        if (dialHistories != null)
        {
            foreach (var dialHistory in dialHistories)
            {
                await connection.ExecuteAsync(dialQuery, new {
                    interviewHistoryId,
                    dialHistory.StartTime,
                    dialHistory.FinishTime,
                    personId,
                    dialHistory.DialerCallOutcome,
                    dialHistory.DialerCallerId,
                    dialHistory.RingTime,
                    dialHistory.JsonCallOutcomeMetadata,
                    surveyId,
                    phoneNumber = dialHistory.RespondentTelephoneNumber
                });
            }
        }

        return interviewHistoryId;
    }
}