using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api;
using System;
using System.Linq;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class SchedulingScriptQueries: ISchedulingScriptQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public SchedulingScriptQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<IEnumerable<SchedulingScript>> GetAll(int companyId)
        {
            var query = "SELECT [ScheduleId], [Name], CASE WHEN ScriptSource IS NULL THEN 0 ELSE 1 END AS IsLaunched FROM [BvSchedule]";

            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return await connection.QueryAsync<SchedulingScript>(query);
        }

        public async Task<List<(DateTime timestamp, string scheduleName)>> GetErrorsTimestampsStartingFromDate(int companyId, DateTime startFrom, int callCenterId)
        {
            var query = @"SELECT [Timestamp], [Name] 
                        FROM [BvScheduleError]
                        JOIN [BvSurveyAssignmentOnCallCenter] ON SurveySID = SurveyId
                        JOIN [BvSchedule] ON [BvSchedule].ScheduleID = [BvScheduleError].ScheduleID
                        WHERE CallCenterId = @CallCenterId AND Timestamp > @StartFrom
                        ORDER BY Timestamp";

            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return (await connection.QueryAsync<(DateTime timestamp, string scheduleName)>(query, new { StartFrom = startFrom, CallCenterId = callCenterId })).ToList();
        }

        public async Task<string> GetName(int companyId, int scheduleId)
        {
            var query = @"
                SELECT 
				schedule.[Name] AS ScheduleName
                FROM BvSchedule AS schedule
	            WHERE schedule.[ScheduleID] = @ScheduleId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<string>(query, new { ScheduleId = scheduleId });
            }
        }

        public async Task<IEnumerable<BvScheduleErrorInfo>> GetErrorsInfoByScheduleId(int companyId, int scheduleId)
        {
            var query = @"
                SELECT 
                error.[ScheduleID],
	            error.[InterviewId],
	            error.[Timestamp],
	            error.[TriggeredBy],
	            error.[ExtendedStatus],
	            error.[RuleNumber],
	            error.[Action],
	            error.[Message],
	            survey.[Name] AS ProjectId, 
	            survey.[Description]  AS SurveyName
	            FROM BvScheduleError AS error
                LEFT JOIN BvSurvey AS survey
	            ON error.[SurveySId] = survey.[SID]
	            WHERE error.[ScheduleID] = @ScheduleId
                ORDER BY error.[Timestamp] DESC";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QueryAsync<BvScheduleErrorInfo>(query, new { ScheduleId = scheduleId });
            }
        }
        
        public async Task<List<SchedulingScript>> SearchAsync(int companyId, string searchText)
        {
            var query = "SELECT [ScheduleId], [Name], CASE WHEN ScriptSource IS NULL THEN 0 ELSE 1 END AS IsLaunched FROM [BvSchedule] WHERE Name like '%' + @SearchText + '%' ESCAPE '\\'";

            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return (await connection.QueryAsync<SchedulingScript>(query, new { SearchText = searchText })).ToList();
        }

        public async Task<List<BvSpShiftType_ListEntity>> GetShiftTypeList(int companyId, int scheduleId)
        {
            var query = @"EXEC [dbo].[BvSpShiftType_List] @ScheduleId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QueryAsync<BvSpShiftType_ListEntity>(query,
                    new
                    {
                        ScheduleId = scheduleId
                    })).ToList();
            }
        }

        public async Task<List<BvSpShift_ListEntity>> GetShiftList(int companyId, int scheduleId, int shiftId = 0, int timezoneId = 0)
        {
            var query = @"EXEC [dbo].[BvSpShift_List] @OwnerSID, @ID, @TimezoneID";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QueryAsync<BvSpShift_ListEntity>(query,
                    new
                    {
                        OwnerSID = scheduleId,
                        ID = shiftId,
                        TimezoneID = timezoneId
                    })).ToList();
            }
        }
    }
}
