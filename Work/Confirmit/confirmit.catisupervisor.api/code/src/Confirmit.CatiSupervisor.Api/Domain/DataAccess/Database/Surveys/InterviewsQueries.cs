using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.FilterModels;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys
{
    public class InterviewsQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        private readonly CatiDatabaseContext _databaseContext;

        public InterviewsQueries(CatiDatabaseContext databaseContext, ISqlConnectionProvider sqlConnectionProvider)
        {
            _databaseContext = databaseContext;
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<Interview> GetInterview(int companyId, int surveyId, int interviewId)
        {
            var queryInterview = @"
SELECT [ID] AS Id, [TelephoneNumber], [RespondentName], [TimezoneID] AS TimezoneId, [TransientState] AS ExtendedStatus, 
    [LastCallTime], [LastCallPersonSID] AS LastCallInterviewerId, [DialingMode], [IsSentToReview], [DialTypeId] AS DialType, [ReviewStatus]
FROM [dbo].[BvInterview]
WHERE [SurveySID] = @SurveySID AND [ID] = @InterviewId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<Interview>(queryInterview,
                    new
                    {
                        SurveySID = surveyId,
                        InterviewId = interviewId,
                    });
            }
        }

        public IQueryable<InterviewsListItemOdata> GetInterviewsIQueryable(InterviewsFilterModel filter)
        {
            return _databaseContext.InterviewsListItemOdata.FromSqlRaw(GetSqlQueryText(filter, false));
        }

        /// <summary>
        /// Returns range of calls data according given filter. If filter is null,
        /// default filter will be taken.
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="query"></param>
        /// <param name="countQuery"></param>
        /// <param name="totalCount">Returns total count of calls.</param>
        /// <returns>Data table with calls.</returns>
        public DataTable GetCallsRange(
            int companyId,
            string query,
            string countQuery,
            out int totalCount)
        {
            using var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            using var cmd = new SqlCommand(query, conn);

            var data = new DataTable();
            new SqlDataAdapter(cmd).Fill(data);

            totalCount = conn.ExecuteScalar<int>(countQuery, CommandType.Text);

            return data;
        }

        public async Task<IDataReader> GetReader(int companyId, InterviewsFilterModel filter)
        {
            var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            var sql = GetSqlQueryText(filter, true);
            return await conn.ExecuteReaderAsync(sql, param: GetSQLParameters(filter));
        }

        public async Task<IDataReader> GetReaderWithPaging(int companyId, int pageSize, int page, InterviewsFilterModel filter)
        {
            var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);

            var sql = GetSqlQueryText(filter, false);
            int offset = (page - 1) * pageSize;

            return await conn.ExecuteReaderAsync($@"
                SELECT * 
                FROM ({sql}) h
                ORDER BY InterviewId
                OFFSET {offset} ROWS
                FETCH NEXT {pageSize} ROWS ONLY",
                param: GetSQLParameters(filter));
        }

        public async Task<int> GetCount(int companyId, InterviewsFilterModel filter)
        {
            var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            var sql = GetSqlQueryText(filter, false);
            return await conn.ExecuteScalarAsync<int>($@"
                SELECT COUNT(*)
                FROM  ({sql}) h",
                param: GetSQLParameters(filter));
        }

        private object GetSQLParameters(InterviewsFilterModel filter)
        {
            return new
            {
                AssignedResourceName = filter.AssignedResourceName,
                LastInterviewerName = filter.LastInterviewerName,
                CallStates = filter.CallStates,
                ExtendedStatusIds = filter.ExtendedStatusIds
            };
        }
        private string GetSqlQueryForSurvey(int surveyId)
        {
            var sql = $@"
                {SqlHints.Recompile}
                SELECT 
                BvInterview.[ID] AS InterviewId,
                BvSurvey.[Name] AS SurveyId,
                BVCall.[ID] AS CallId,
                BvCall.[Priority], 
                BvCall.[TimeInShift]  AS TimeToCall, 
                CASE BvCall.[ExpireTime] WHEN '9999-01-01 00:00:00.000' THEN NULL ELSE BvCall.[ExpireTime] END AS ExpireTime, 
                ISNULL(BvInterview.[TelephoneNumber], '' ) AS TelephoneNumber,
                ISNULL(BvInterview.[RespondentName], '' ) AS RespondentName,
                ISNULL(BvPerson.[Name], '' ) AS LastInterviewerName,
                BvPerson.[SID] AS LastInterviewerId,
                ISNULL(BvState.[Name], '')  AS ExtendedStatusName,
                BvInterview.TransientState AS ExtendedStatusId,
                BvInterview.[LastCallTime] AS TimeOfLastCall,
                CAST(BvInterview.[DialingMode] AS int)  AS DialingMode,
                BvAppointment.[Time] AS AppointmentTime,
                ISNULL(CFinterview.[CallAttemptCount], 0 ) AS CallAttemptsCount,
                BvAppointment.[ExpTime] AS AppointmentExpiration,
                ISNULL(BvTimezone.[Name], '' ) AS TimezoneName,
                BvTimezone.[ID] AS TimezoneId,
                ISNULL(BvShiftType.[Name], CASE WHEN BvCall.[ShiftTypeID] =-2147483648 THEN 'None' WHEN BvCall.[ShiftTypeID] <=0 THEN 'Any Valid' ELSE NULL END ) AS ShiftType,
                CASE WHEN BvCall.[ShiftTypeID] > 0 THEN BvCall.[ShiftTypeID] ELSE NULL END  AS ShiftTypeId,
                BvCall.[CallState],
                ISNULL(BvViewPersonAndGroup.[Name], '') AS AssignedResourceName,
                BvViewPersonAndGroup.[SID] AS AssignedResourceId,
                CAST(BvInterview.[ReviewStatus] AS int)  AS ReviewStatus,
                BvDialType.[Name] as DialTypeName,
                CAST(BvInterview.DialTypeId as int) AS DialTypeId
                FROM BvInterview
                LEFT JOIN BvSurvey ON BvSurvey.SID = BvInterview.SurveySID
                LEFT JOIN BvSvySchedule AS BvCall ON BvCall.InterviewId = BvInterview.ID AND BvCall.SurveySID = BvInterview.SurveySID
                LEFT JOIN BvState ON BvState.StateID = BvInterview.TransientState AND BvState.StateGroupID = BvSurvey.StateGroupID
                LEFT JOIN BvAppointment ON BvCall.ApptID = BvAppointment.[ID] AND BvAppointment.State = 1
                LEFT JOIN BvTimezone ON BvTimezone.[ID] = BvInterview.TimezoneID  
                LEFT JOIN BvShiftZones ON BvShiftZones.[ID] = BvCall.ShiftTypeID  
                LEFT JOIN BvShiftType ON  BvShiftType.ObjectID = BvShiftZones.ShiftTypeID  
                LEFT JOIN BvViewPersonAndGroup ON BvViewPersonAndGroup.SID = BvCall.ExplicitSID
                LEFT JOIN BvDialType ON BvDialType.[ID] = BvInterview.DialTypeId
                LEFT JOIN BvPerson ON BvPerson.[SID] = BvInterview.LastCallPersonSID 
                LEFT JOIN BvReplicatedData_{surveyId} CFinterview ON CFinterview.respid = BvInterview.ID
                WHERE 
	                BvInterview.SurveySID = {surveyId}";

            return sql;
        }
        private string GetSqlQueryText(InterviewsFilterModel filter, bool orderByInterviewId)
        {
            var sql = GetSqlQueryForSurvey(filter.SurveyId);

            if (filter.AssignedResourceName != null)
            {
                sql += " AND BvViewPersonAndGroup.[Name] = @AssignedResourceName";
            }

            if (filter.ExtendedStatusIds != null && filter.ExtendedStatusIds.Length != 0)
            {
                sql += " AND BvInterview.TransientState IN @ExtendedStatusIds";
            }

            if (filter.CallStates != null && filter.CallStates.Length != 0)
            {
                sql += " AND BvCall.[CallState] IN @CallStates";
            }

            if (filter.Scheduled.HasValue)
            {
                if (filter.Scheduled.Value)
                    sql += " AND BvCall.[CallState] IS NOT NULL";
                else
                    sql += " AND BvCall.[CallState] IS NULL";
            }

            if (filter.LastInterviewerName != null)
            {
                sql += " AND BvPerson.[Name] = @LastInterviewerName";
            }

            if (orderByInterviewId)
                sql += " ORDER BY BvInterview.[ID]";


            return sql;
        }
    }
}