using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using ManagementMultimodeInstance;
using Newtonsoft.Json;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;

public class DialingAttemptsQueries
{
    private readonly ISqlConnectionProvider _sqlConnectionProvider;

    public DialingAttemptsQueries(ISqlConnectionProvider sqlConnectionProvider)
    {
        _sqlConnectionProvider = sqlConnectionProvider;
    }

    public async Task<string> GetDialerTelephonyNumber(int companyId, int surveyId, int interviewId)
    {
        await using var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        var query = "SELECT [DialerTelephoneNumber] FROM [BvActiveDial] WHERE [SurveyId] = @surveyId AND [InterviewId] = @interviewId";
        return await conn.QuerySingleOrDefaultAsync<string>(query, new { surveyId, interviewId });
    }

    public async Task<List<CatiDialingAttempt>> GetDialingAttempts(int companyId, int surveyId, int interviewId)
    {
        var result = new List<CatiDialingAttempt>();
        var query = @"
                declare @historyId int;

                select top(1) @historyId=Id from BvHistory where SurveyId = @surveyId and InterviewId = @interviewId order by firedTime desc

                select dh.ID as DialId, dh.StartTime, dh.FinishTime, dh.DialerCallerId, dh.RingTime, dh.JsonCallOutcomeMetadata, dh.DialerCallOutcome, dh.RespondentTelephoneNumber as TelephoneNumber
                from BvDialHistoryToInterviewHistory dhtih
                left join BvDialHistory dh on dh.ID = dhtih.DialHistoryId
                where dhtih.InterviewHistoryId = @historyId
                order by dhtih.FinishTime";

        using var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
        var reader = await conn.ExecuteReaderAsync(query, new { surveyId, interviewId });
        
        while (reader.Read())
        {
            var json = reader["JsonCallOutcomeMetadata"] == DBNull.Value ? null : (string)reader["JsonCallOutcomeMetadata"];
            var callOutcomeMetadata = json != null ? JsonConvert.DeserializeObject<Dictionary<string, string>>(json) : null;
            result.Add(new CatiDialingAttempt() {
                DialId = (int)reader["DialId"],
                StartTime = reader["StartTime"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["StartTime"],
                FinishTime = reader["FinishTime"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["FinishTime"],
                RingTime = reader["RingTime"] == DBNull.Value ? (int?)null : (int)reader["RingTime"],
                DialerCallerId = reader["DialerCallerId"] == DBNull.Value ? null : (string)reader["DialerCallerId"],
                DialerCallOutcome = reader["DialerCallOutcome"] == DBNull.Value ? (int?)null : (int)reader["DialerCallOutcome"],
                TelephoneNumber = reader["TelephoneNumber"] == DBNull.Value ? null : (string)reader["TelephoneNumber"],
                CallOutcomeMetadata = callOutcomeMetadata
            });
        }

        return result;
    }
}