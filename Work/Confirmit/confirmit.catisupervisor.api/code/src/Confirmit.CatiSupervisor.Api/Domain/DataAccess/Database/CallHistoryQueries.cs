using Confirmit.CatiSupervisor.Api.Domain.Models;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class CallHistoryQueries(
        ISqlConnectionProvider sqlConnectionProvider,
        CatiDatabaseContextProvider databaseContextProvider)
    {
        public IQueryable<CallHistory> GetCallHistoryIQueryable()
        {
            return databaseContextProvider.GetReadonlyDbContext().CallHistory
                .FromSqlRaw(GetSqlQueryText(null, null, null));
        }

        public async Task<IDataReader> GetReader(int companyId,
            string[] surveyIds,
            DateTime? startTime,
            DateTime? endTime)
        {
            var conn = sqlConnectionProvider.GetReadonlyConnectionForSpecificCompany(companyId);
            var sql = GetSqlQueryText(surveyIds, startTime, endTime);
            return await conn.ExecuteReaderAsync(sql, GetSqlParams(surveyIds, startTime, endTime));
        }

        public async Task<IDataReader> GetReader(
            int companyId,
            int pageSize,
            int page,
            string[] surveyIds,
            DateTime? startTime,
            DateTime? endTime)
        {
            var conn = sqlConnectionProvider.GetReadonlyConnectionForSpecificCompany(companyId);

            var sql = GetSqlQueryText(surveyIds, startTime, endTime);
            int offset = (page - 1) * pageSize;

            return await conn.ExecuteReaderAsync($@"
                SELECT * 
                FROM ({sql}) h
                ORDER BY Id
                OFFSET {offset} ROWS
                FETCH NEXT {pageSize} ROWS ONLY",
                param: GetSqlParams(surveyIds, startTime, endTime));
        }

        public async Task<int> GetCount(
            int companyId,
            string[] surveyIds,
            DateTime? startTime,
            DateTime? endTime)
        {
            var conn = sqlConnectionProvider.GetReadonlyConnectionForSpecificCompany(companyId);
            var sql = GetSqlQueryText(surveyIds, startTime, endTime);
            return await conn.ExecuteScalarAsync<int>($@"
                SELECT COUNT(*)
                FROM  ({sql}) h",
                param: GetSqlParams(surveyIds, startTime, endTime));
        }

        private object GetSqlParams(string[] surveyIds, DateTime? startTime, DateTime? endTime)
        {
            return new
            {
                SurveyIds = surveyIds?.Where(x => !String.IsNullOrEmpty(x)),
                startTime,
                endTime
            };
        }

        private string GetSqlQueryText(
            string[] surveyIds,
            DateTime? startTime,
            DateTime? endTime)
        {
            var catiRoleId = 2;
            var sql = $@"
                    {SqlHints.Recompile}
                    SELECT
                        h.ID, 
                        DATEADD(ss, -h.Duration, h.FiredTime) as Time,
                        h.FiredTime AS EndTime,
                        s.Name AS SurveyId, 
                        h.InterviewId, 
                        h.PersonSID AS InterviewerId,
                        p.Name As InterviewerName,
                        h.TelephoneNumber, 
                        h.ITS AS ExtendedStatus,
                        e.AaporCode AS AaporCode,
                        h.Duration,
                        h.OpenEndReviewDuration,
                        h.WaitingTime,
                        h.PreviewTime,
                        h.ConnectedTime,
                        h.WrapTime, 
                        h.CallCenterID,
                        h.CallAttemptNumber,
                        h.Custom1,
                        h.Custom2,
                        h.Custom3,
                        h.Custom4,
                        h.Custom5
                    FROM     
                        dbo.BvHistory AS h 
                    LEFT OUTER JOIN
                        dbo.BvSurvey AS s 
                            ON h.SurveyId = s.SID 
                    LEFT OUTER JOIN
                        dbo.BvPerson AS p 
                            ON p.SID = h.PersonSID
                    LEFT OUTER JOIN
                        dbo.BvState AS e
                            ON e.StateGroupID = s.StateGroupID AND e.StateID = h.ITS
                    WHERE  
                        (h.RoleID = {catiRoleId}) AND 
                        (h.InterviewId IS NOT NULL)";

            if (surveyIds != null && surveyIds.Length != 0)
                sql += $" AND s.Name IN @SurveyIds";
            if (startTime != null)
                sql += " AND h.FiredTime >= @StartTime";
            if (endTime != null)
                sql += " AND h.FiredTime <= @EndTime";

            return sql;
        }
    }
}
