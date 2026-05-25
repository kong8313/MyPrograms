using System.Data;
using System.Collections.Generic;
using System.Linq;using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys
{
    public class CallQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public CallQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<Call> GetCall(int companyId, int surveyId, int interviewId)
        {
            string query = @"
SELECT
   [CallState] AS State, [ShiftTypeID] ShiftID, [TimeInShift] AS TimeToCall, [ExpireTime] AS TimeToExpire, [Priority]
FROM [dbo].[BvSvySchedule]
WHERE SurveySID = @SurveyID AND InterviewID = @InterviewID";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<Call>(query,
                    new
                    {
                        SurveyID = surveyId,
                        InterviewID = interviewId,
                    });
            }
        }

        public async Task<int> AddCall(int companyId, BvSvySchedule call, int its, int timezoneId, int fcdBehaviorType)
        {
            int? callTz = null;
            int resource = 0;
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId) ;
            
            var parameters = new DynamicParameters();
            parameters.Add("@ID", call.Id, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@ApptID", call.ApptId, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@SurveySID", call.SurveySid, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@InterviewID", call.InterviewId, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@CallState", call.CallState, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@ShiftTypeID", call.ShiftTypeId, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@Priority", call.Priority, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@TimeInShift", call.TimeInShift, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@ExpireTime", call.ExpireTime, DbType.DateTime, ParameterDirection.Input);
            parameters.Add("@Resource", resource, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@RuleNumber", call.RuleNumber, DbType.Guid, ParameterDirection.Input);
            parameters.Add("@DefaultTimeZoneID", timezoneId, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@FcdBehaviorAlgorithm", fcdBehaviorType, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@transientState", its, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@DialTypeId", call.DialTypeId, DbType.Int16, ParameterDirection.Input);
            parameters.Add("@Type", call.Type, DbType.Int16, ParameterDirection.Input);
            parameters.Add("@DialerId", call.DialerId, DbType.Int32, ParameterDirection.Input);
            parameters.Add("@ActiveDialId", call.ActiveDialId, DbType.Int32, ParameterDirection.Input);
            // ReSharper disable once ExpressionIsAlwaysNull
            parameters.Add("@CallTz", callTz, DbType.Int32, ParameterDirection.Input);

            parameters.Add("@ReturnValue", DbType.Int32, direction:ParameterDirection.ReturnValue);

            await connection.ExecuteAsync("BvSpSvySch_Insert", parameters, commandType: CommandType.StoredProcedure);
            return parameters.Get<int>("@ReturnValue");
        }

        public async Task<int> GetNumberOfCallsWithNonDefaultShiftType(int companyId, int surveySid)
        {
            var query = @"SELECT COUNT(*) 
                        FROM [BvSvySchedule]
                        WHERE SurveySID = @SurveySid AND ShiftTypeID > 0";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<int>(query,
                    new
                    {
                        SurveySid = surveySid,
                    });
            }
        }

        public async Task<IReadOnlyList<ShiftTypeChange>> GetShiftTypesThatNeedChange(int companyId, int newScheduleId, int surveySid)
        {
            var query = @"SELECT DISTINCT shiftTypesInner.ShiftTypeName as ShiftTypeCurrent, ObjectID as ShiftTypeAnalogId 
                         FROM [BvSvySchedule] as calls
                         INNER JOIN [BvViewInnerShiftType] as shiftTypesInner ON calls.ShiftTypeID = shiftTypesInner.ShiftTypeId
                         LEFT JOIN [BvShiftType] ON Name = shiftTypesInner.ShiftTypeName AND OwnerSID = @OwnerSID
                         WHERE calls.ShiftTypeID > 0 AND SurveySID = @SurveyId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QueryAsync<ShiftTypeChange>(query,
                    new
                    {
                        SurveyId = surveySid,
                        OwnerSID = newScheduleId
                    })).ToList();
            }
        }
    }
}