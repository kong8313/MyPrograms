using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.TableType;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.NetCore.Cati.Framework.Common;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys
{
    public class SurveysQueries
    {
        private enum UserSurveyListType
        {
            Recent = 1
        }

        private readonly CatiDatabaseContext _databaseContext;
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public SurveysQueries(CatiDatabaseContext databaseContext, ISqlConnectionProvider sqlConnectionProvider)
        {
            _databaseContext = databaseContext;
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<BvSurvey> TryGetByProjectIdAsync(string projectId, int callCenterId)
        {
            var query = "SELECT * FROM [dbo].[BvFnSurvey_GetByCallCenterId](@CallCenterId) WHERE Name = @ProjectId";
            return await _databaseContext.BvSurvey.FromSqlRaw(query,
                    new SqlParameter("@CallCenterId", callCenterId),
                    new SqlParameter("@ProjectId", projectId))
                .SingleOrDefaultAsync();
        }

        public async Task<BvSurveyWithAggregatedData> GetSurveyWithAggregatedData(int companyId, string projectId, int callCenterId)
        {
            var query = $@"
                SELECT 
                    s.*,
                    (SELECT Sum(Cnt) FROM BvSampleStatusSummary sss WHERE sss.SurveySID = s.SID) AS TotalSampleSize,
                    asas.ScheduledCallsCount ScheduledInterviewsCount,
                    (SELECT SUM(Cnt) FROM BvSampleStatusSummary sss WHERE sss.SurveySID = s.SID AND ITS = {(int)CallOutcome.FreshSample}) FreshSampleInterviewsCount,
                    (SELECT SUM(Cnt) FROM BvSampleStatusSummary sss WHERE sss.SurveySID = s.SID AND ITS = {(int)CallOutcome.Completed}) CompletedInterviewsCount,
                    (SELECT SUM(Cnt) FROM BvSampleStatusSummary sss WHERE sss.SurveySID = s.SID AND ITS = {(int)CallOutcome.Appointment}) AppointmentInterviewsCount,
                    (SELECT COUNT(*) FROM BvTasks WHERE BvTasks.SurveySID = s.SID) ActiveInterviewsCount,
                    BvStateGroup.Name StateGroupName,
                    BvSchedule.Name ScheduleName
                FROM BvSurvey s
                LEFT JOIN BvSurveyAssignmentOnCallCenter sa ON s.SID = sa.SurveyId AND sa.CallCenterId = @CallCenterID
                LEFT JOIN BvAggregateSurveyAlertStatus asas ON s.SID = asas.SID
                LEFT JOIN BvStateGroup ON BvStateGroup.ID = s.StateGroupID
                LEFT JOIN BvSchedule ON BvSchedule.ScheduleID = s.ScheduleID
                WHERE 
                    s.Name = @ProjectId AND
                    (@CallCenterID IS NULL OR sa.CallCenterId IS NOT NULL)";

            using (var conn = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await conn.QuerySingleOrDefaultAsync<BvSurveyWithAggregatedData>(query, new { ProjectId = projectId, CallCenterID = callCenterId });
            }
        }

        public async Task<int> GetSurveyIdByProjectId(int companyId, string projectId)
        {
            var query = "SELECT SID FROM BvSurvey WHERE Name = @ProjectId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query,
                    new { ProjectId = projectId });
            }
        }

        public async Task<string> GetProjectIdById(int companyId, int surveyId)
        {
            var query = "SELECT Name FROM BvSurvey WHERE Sid = @SurveyId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<string>(query,
                    new { SurveyId = surveyId });
            }
        }

        public async Task<BvSurvey> GetSurveyById(int companyId, int surveyId)
        {
            var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return await GetSurveyById(surveyId, connection, null);
        }

        public async Task<BvSurvey> GetSurveyById(int surveyId, SqlConnection openedConnection, SqlTransaction transaction)
        {
            var query = "SELECT * FROM BvSurvey WHERE Sid = @SurveyId";
            return await openedConnection.QuerySingleOrDefaultAsync<BvSurvey>(query,
                new { SurveyId = surveyId }, transaction);
        }

        public async Task<BvSurvey> GetSurveyByProjectId(int companyId, string projectId)
        {
            var query = "SELECT * FROM BvSurvey WHERE Name = @ProjectId";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<BvSurvey>(query,
                    new { ProjectId = projectId });
            }
        }

        public async Task SetCallDeliveryMode(int companyId, int surveyId, bool mode)
        {
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync("BvSpSetCallDeliveryMode", new
                {
                    SurveyId = surveyId,
                    Mode = mode
                }, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task UpdateAsync(int companyId, BvSurvey survey)
        {
            var storedProcedureName = @"[dbo].[BvSpSurvey_Update]";

            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            var values = new
            {
                SID = survey.Sid,
                Name = survey.Name,
                Description = survey.Description,
                QuotaType = survey.QuotaType,
                DialMode = survey.DialMode,
                forceOpnRev = survey.ForceOpnRev,
                StateGroupID = survey.StateGroupId,
                RecWholeInt = survey.RecWholeInt,
                InterviewScreenRecording = survey.InterviewScreenRecording,
                DestinationTableName = survey.DestinationTableName,
                ReplicationStatus = survey.ReplicationStatus,
                ScheduleID = survey.ScheduleId,
                DialerParameters = survey.DialerParameters,
                IsTelephoneBlacklistSupported = survey.IsTelephoneBlacklistSupported,
                IsRespondentsDynamicCreationAllowed = survey.IsRespondentsDynamicCreationAllowed,
                NotificationEmail = survey.NotificationEmail,
                EnforceHttps = survey.EnforceHttps,
                LastTouchTime = survey.LastTouchTime,
                SurveySchedulingMode = survey.SurveySchedulingMode,
                ClusteredQuotaName = survey.ClusteredQuotaName,
                ClusteredQuotaThreshold = survey.ClusteredQuotaThreshold,
                DialerId = survey.DialerId,
                Target = survey.Target,
                InternalTransferType = survey.InternalTransferType,
                ExternalTransferType = survey.ExternalTransferType,
                IsLiveMonitoringEnabled = survey.IsLiveMonitoringEnabled,
                IsQuotaInCatiDb = survey.IsQuotaInCatiDb,
                InboundCallBehavior = survey.InboundCallBehavior,
                Comment = survey.Comment,
                IsStateLocked = survey.IsStateLocked,
            };

            await connection.QueryAsync(storedProcedureName, values, commandType: CommandType.StoredProcedure);
        }

        public async Task<IEnumerable<BvSpUserSurveyListGetEntity>> GetRecentSurveys(int companyId, string userName, int callCenterId)
        {
            var query = @"EXEC [dbo].[BvSpUserSurveyList_Get] @UserName, @ListType, @CallCenterId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<BvSpUserSurveyListGetEntity>(query,
                    new
                    {
                        UserName = userName,
                        ListType = UserSurveyListType.Recent,
                        CallCenterId = callCenterId
                    });
            }
        }

        public IQueryable<SurveysListItem> GetSurveysList(string userName, int callCenterId)
        {
            return _databaseContext.SurveysListItem.FromSqlRaw($@"
                {SqlHints.Recompile}
                SELECT
                    sv.SID AS Id,
                    sv.Name AS ProjectId,
                    sv.Description AS Name,
                    sv.ScheduleId AS ScheduleId,
                    sch.Name AS ScheduleName,
                    sv.State AS State,
                    sv.Target,
                    sv.Comment,
                    sv.IsStateLocked,
                    CAST(sv.DialMode AS int) AS DialMode,
                    (SELECT Sum(Cnt) AS Cnt FROM BvSampleStatusSummary WHERE SurveySID = sv.SID AND ITS = {(int)CallOutcome.FreshSample}) AS FreshSampleInterviewsCount,
                    (SELECT Sum(Cnt) AS Cnt FROM BvSampleStatusSummary WHERE SurveySID = sv.SID) AS TotalSampleSize,
                    (SELECT Sum(Cnt) AS Cnt FROM BvSampleStatusSummary WHERE SurveySID = sv.SID AND ITS = {(int)CallOutcome.Completed}) AS CompletedInterviewsCount,
                    agg.ScheduledCallsCount AS ScheduledInterviewsCount,
                    agg.InterviewersLoggedCount AS ActiveInterviewsCount,
                    sv.StateGroupId AS ExtendedStatusListId,
                    stgr.Name AS ExtendedStatusListName
                FROM BvSurvey AS sv
                INNER JOIN BvUserSurveyPermission AS usp
                    ON (usp.UserName = @UserName AND usp.SurveySID = sv.SID)
                LEFT JOIN BvSchedule AS sch
	                ON sv.ScheduleId = sch.ScheduleID
                LEFT JOIN BvAggregateSurveyAlertStatus AS agg
	                ON sv.SID = agg.SID
                LEFT JOIN BvStateGroup as stgr
                    ON sv.StateGroupId = stgr.Id
                LEFT JOIN BvSurveyAssignmentOnCallCenter AS cntr
                    on sv.SID = cntr.SurveyId 
                WHERE 
                    sv.State <> {(int)NetCore.Cati.Framework.Common.SurveyState.SoftDeleted}
                    AND cntr.CallCenterId = @CallCenterId", new SqlParameter("UserName", userName), new SqlParameter("CallCenterId", callCenterId));
        }

        public async Task<List<SurveyBaseListItem>> GetBaseSurveyDataList(int companyId, string userName, int callCenterId)
        {
            var query = $@"
                {SqlHints.Recompile}
                SELECT
                    s.SID AS Id,
                    s.Name AS ProjectId,
                    s.Description AS Name
                FROM BvSurvey AS s WITH (NOLOCK)
                INNER JOIN BvUserSurveyPermission AS usp WITH (NOLOCK)
                    ON (usp.UserName = @UserName AND usp.SurveySID = s.SID)
                INNER JOIN BvSurveyAssignmentOnCallCenter AS cc WITH (NOLOCK)
                    ON s.SID = cc.SurveyId
                WHERE 
                    s.State <> {(int)NetCore.Cati.Framework.Common.SurveyState.SoftDeleted}
                    AND cc.CallCenterId = @CallCenterId";
            
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return (await connection.QueryAsync<SurveyBaseListItem>(query, new
                { CallCenterId = callCenterId, UserName = userName })).ToList();
        }
        
        public async Task<List<BvSurvey>> GetOpenSurveysAssignedOnInterviewer(int companyId, int interviewerId, string[] projectIds)
        {
            projectIds ??= Array.Empty<string>();
            var query = "EXEC BvSpPerson_GetSurveys @InterviewerId, @ProjectIds";
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return (await connection.QueryAsync<BvSurvey>(query, new
            { InterviewerId = interviewerId, ProjectIds = BvStringArrayTypeAdapter.CreateQueryParameter(projectIds) })).ToList();
        }

        public async Task UpdateRecentSurveysList(int companyId, string userName, int surveyId)
        {
            var query = @"EXEC [dbo].[BvSpUserSurveyList_Insert] @UserName, @ListType, @SurveyId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query,
                    new
                    {
                        UserName = userName,
                        ListType = UserSurveyListType.Recent,
                        SurveyId = surveyId
                    });
            }
        }

        public async Task UpdateSurveyLockedStateAsync(string projectId, bool isLocked)
        {
            var query = "UPDATE [dbo].[BvSurvey] SET [IsStateLocked] = @IsLocked WHERE Name = @ProjectId";

            await _databaseContext.Database.ExecuteSqlRawAsync(query,
                new SqlParameter("@IsLocked", isLocked),
                new SqlParameter("@ProjectId", projectId));
        }

        public async Task<List<BvSurvey>> SearchAsync(int companyId, string userName, int callCenterId, string searchText)
        {
            var query = $@"SELECT TOP 100 sv.* 
                        FROM BvSurvey AS sv
                        INNER JOIN BvUserSurveyPermission AS usp
                        ON (usp.UserName = @UserName AND usp.SurveySID = sv.SID) 
                        INNER JOIN BvSurveyAssignmentOnCallCenter AS cntr
                        ON sv.SID = cntr.SurveyId 
                        WHERE sv.State <> {(int)NetCore.Cati.Framework.Common.SurveyState.SoftDeleted}
                        AND cntr.CallCenterId = @CallCenterId
                        AND (sv.Name like '%' + @SearchText + '%' ESCAPE '\' OR Description like '%' + @SearchText + '%' ESCAPE '\')";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QueryAsync<BvSurvey>(query,
                    new { SearchText = searchText, UserName = userName, CallCenterId = callCenterId })).ToList();
            }
        }
    }
}