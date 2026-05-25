using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.Common;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class InterviewQueries : IInterviewQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public InterviewQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<Interview> GetAsync(int companyId, int surveyId, int interviewId)
        {
            var query = "SELECT ID as InterviewId, SurveySID as SurveyId, ConfirmitSid as SID, ISNULL( TimezoneId, 0 ) as TimezoneId, " +
                        "RespondentName as RespondentName, TelephoneNumber as PhoneNumber, ExtensionNumber, DialingMode, TransientState " +
                        "FROM BvInterview " +
                        "WHERE SurveySID = @SurveyId AND ID = @InterviewId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<Interview>(query, new { SurveyId = surveyId, InterviewId = interviewId });
            }
        }

        public async Task<DataTable> GetSurveyInterviews(int companyId, int surveyId, int personId, AssignmentListMode personAssignmentMode, int dialTypeId,
            List<string> searchableColumnNames, string filterQuery, DynamicParameters filterParams, int? interviewsCountShownInManualMode,
            bool orderByPriority, bool useRandomization, int randomizationPoolSize, bool manualCallsInsideShiftOnly)
        {
            var useFilterQuery = !String.IsNullOrEmpty(filterQuery);
            var whereSql = useFilterQuery ? $"WHERE {filterQuery}" : "";
            var replicatedTableName = $"BvReplicatedData_{surveyId}";
            var replicatedColumns = searchableColumnNames.Select(columnName => $", {replicatedTableName}.[{columnName}] AS {Constants.VariableAliasPrefix}{columnName}").ToArray();
            var replicatedColumnAliases = searchableColumnNames.Select(columnName => $", {Constants.VariableAliasPrefix}{columnName}").ToArray();

            var additionalSelect = @$",
                    BvInterview.[RespondentName],
                    BvInterview.[TelephoneNumber],
                    BvState.[Name] as [ITSName],
                    BvInterview.[TimezoneID]
                {String.Join("", replicatedColumns)}";

            var additionalJoins = @$"
                LEFT JOIN {replicatedTableName} 
                    ON respId = BvSvySchedule.InterviewID
                LEFT JOIN BvSurvey 
                    ON BvSurvey.SID = @SurveyId
                LEFT JOIN BvInterview 
                    ON BvInterview.SurveySID = @SurveyId AND BvInterview.ID = BvSvySchedule.InterviewID AND BvInterview.TransientState <> {(int)CallOutcome.Completed}
                LEFT JOIN BvState 
                    ON BvState.StateGroupID = BvSurvey.StateGroupID AND BvState.StateID = BvInterview.TransientState";

            var selectSql = @$"
                SELECT BvSvySchedule.[InterviewID],
                BvSvySchedule.[Priority] as [Priority],
                BvSvySchedule.[TimeInShift] as [TimeToCall]
                {(useFilterQuery ? additionalSelect : "")}
                FROM BvSvySchedule";

            if (useFilterQuery)
                selectSql += additionalJoins;

            if (personAssignmentMode == AssignmentListMode.AssignedCallsOnly)
                selectSql += @$"
                    INNER JOIN BvLoginGroup WITH (NOLOCK) 
                        ON BvLoginGroup.PersonSID = @PersonId AND BvLoginGroup.ObjectSID = BvSvySchedule.ExplicitSID";

            if (manualCallsInsideShiftOnly)
                selectSql += @" 
                    INNER JOIN BvActiveShiftTypeZone a on a.Surveyid = @SurveyId AND  BvSvySchedule.ShiftTypeID = a.Id";

            selectSql += @$"
                WHERE BvSvySchedule.CallState = {(int)CallState.Scheduled} AND BvSvySchedule.SurveySID = @SurveyId AND BvSvySchedule.DialTypeId = @DialTypeId";

            if (manualCallsInsideShiftOnly)
                selectSql += " AND (BvSvySchedule.[TimeInShift] <= @date)";

            var orderByPrioritySql = orderByPriority ? " ORDER BY BvSvySchedule.Priority DESC" : "";

            var topQuery = "";

            if (useRandomization)
            {
                var orderByRandom = orderByPriority ? "ORDER BY BvSvySchedule.Priority DESC, NewID()" : "ORDER BY NewID()";
                topQuery = @$" 
                    SELECT TOP (@InterviewsCountShownInManualMode) *
		        FROM (
		            SELECT TOP (@RandomizationPoolSize) * FROM ({selectSql}) AS BvSvySchedule {whereSql} {orderByPrioritySql}
		        )AS BvSvySchedule {orderByRandom}";
            }
            else
            {
                topQuery = @$"
                    SELECT TOP (@InterviewsCountShownInManualMode) * 
                    FROM ({selectSql}) AS BvSvySchedule {whereSql} {orderByPrioritySql}";
            }

            var sql = @$"
                DECLARE @date DATETIME = GETUTCDATE();
                SELECT 
                    BvSvySchedule.[InterviewID],
                    {(useFilterQuery ? "BvSvySchedule.[RespondentName]" : "BvInterview.[RespondentName]")},
                    {(useFilterQuery ? "BvSvySchedule.[TelephoneNumber]" : "BvInterview.[TelephoneNumber]")},
                    {(useFilterQuery ? "BvSvySchedule.[ITSName]" : "BvState.[Name] AS [ITSName]")},
                    BvSvySchedule.[TimeToCall],
                    {(useFilterQuery ? "BvSvySchedule.[TimezoneID]" : "BvInterview.[TimezoneID]")}
                    {(useFilterQuery ? String.Join("", replicatedColumnAliases) : String.Join("", replicatedColumns))} 
                FROM ({topQuery}) AS BvSvySchedule";

            if (!useFilterQuery)
                sql += additionalJoins;

            sql += orderByPrioritySql;

            filterParams ??= new DynamicParameters();
            filterParams.Add("SurveyId", surveyId);
            filterParams.Add("PersonId", personId);
            filterParams.Add("DialTypeId", dialTypeId);
            filterParams.Add("InterviewsCountShownInManualMode", interviewsCountShownInManualMode);
            filterParams.Add("RandomizationPoolSize", randomizationPoolSize);

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var reader = await connection.ExecuteReaderAsync(sql, filterParams);
                var table = new DataTable();
                table.Load(reader);
                return table;
            }
        }

        public async Task<int> IncrementCallAttemptCount(string projectId, int interviewId)
        {
            var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(projectId);

            string query = $@"
                    DECLARE @tmp TABLE (CallAttemptCount INT PRIMARY KEY);
                    
                    UPDATE {surveyConnectionInfo.SchemaName}.respondent 
                    SET CallAttemptCount = ISNULL( CallAttemptCount, 0 ) + 1, 
                        TotalAttempts = ISNULL( TotalAttempts, 0 ) + 1
                    OUTPUT INSERTED.CallAttemptCount INTO @tmp(CallAttemptCount)
                    WHERE respID = @RespId
                    
                    SELECT * FROM @tmp";

            using (var connection = surveyConnectionInfo.Connection)
            {
                return await connection.ExecuteScalarAsync<int>(query, new {
                    RespId = interviewId
                });
            }
        }
        
        public async Task<int> GetCallAttemptCount(string projectId, int interviewId)
        {
            var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(projectId);

            string query = $@"SELECT TRY_CAST(ISNULL(CallAttemptCount, 0) AS INT) FROM {surveyConnectionInfo.SchemaName}.respondent WHERE respID = @RespId";

            using (var connection = surveyConnectionInfo.Connection)
            {
                return await connection.ExecuteScalarAsync<int>(query, new {
                    RespId = interviewId
                });
            }
        }

        public async Task<(int?, string)> GetItsAndStatusFromSurvey(string projectId, int interviewId)
        {
            var surveyConnectionInfo = _sqlConnectionProvider.GetSurveyConnectionInfo(projectId);

            string query = $@"
                    SELECT its, [status] 
                    FROM {surveyConnectionInfo.SchemaName}.response_control 
                    WHERE respid = @RespId";

            using (var connection = surveyConnectionInfo.Connection)
            {
                return await connection.QuerySingleOrDefaultAsync<(int?, string)>(query, new {
                    RespId = interviewId
                });
            }
        }

        public async Task<int> GetNextLinkedInterviewSessionId(int companyId)
        {
            var query = "SELECT NEXT VALUE FOR [dbo].[LinkedInterviewSessionSequence] AS FirstUse";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query);
            }
        }

        public async Task SetInterviewStatusToBlacklist(int companyId, int surveyId, int interviewId)
        {
            const string query = "UPDATE [BvInterview] " +
                                 "SET TransientState = @TransientState " +
                                 "WHERE ID = @InterviewId AND SurveySID = @SurveyId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new { SurveyId = surveyId, InterviewId = interviewId, TransientState = (int)CallOutcome.Blacklist });
            }
        }

        public async Task SetCallStateAsToBeDeleted(int companyId, int surveyId, int interviewId)
        {
            const string query = "UPDATE BvSvySchedule " +
                                 "SET CallState = @CallState " +
                                 "WHERE InterviewID = @InterviewId AND SurveySID = @SurveyId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new { SurveyId = surveyId, InterviewId = interviewId, CallState = (int)CallState.ToBeDeleted });
            }
        }
    }
}