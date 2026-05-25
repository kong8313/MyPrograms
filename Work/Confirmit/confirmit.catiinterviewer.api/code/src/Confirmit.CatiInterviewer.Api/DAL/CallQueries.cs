using System.Data;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class CallQueries : ICallQueries
    {
        private const string SelectQuery = "SELECT ID as Id, SurveySID as SurveyId, InterviewID as InterviewId, " +
                                           "TimeInShift, ExpireTime as TimeToExpire, Priority, ApptID as AppointmentId, " +
                                           "ExplicitType as ResourceType, RuleNumber, OldPriority, " +
                                           "ConditionValue, CellId, DialTypeId, Type, DialerId, ActiveDialId " +
                                           "FROM BvSvySchedule";

        private readonly ITimeService _timeService;
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public CallQueries(ITimeService timeService, ISqlConnectionProvider sqlConnectionProvider)
        {
            _timeService = timeService;
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<Call> GetAsync(int companyId, int surveyId, int interviewId)
        {
            const string query = SelectQuery + " WHERE SurveySID = @SurveyId AND InterviewId = @InterviewId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<Call>(query, new { SurveyId = surveyId, InterviewId = interviewId });
            }
        }

        public async Task Schedule(int companyId, int defaultTimezoneId, int endOfShiftThreshold)
        {
            var query = "BEGIN TRAN; EXEC BvSpSvyScheduleRuntimeStatistics_ProcessDelta; COMMIT TRAN;" +
                        "BEGIN TRAN; EXEC BvSpQueueUpSheduleTask3 @Now, @DefaultTimezoneId, @EndOfShiftThreshold, 60 * 2; COMMIT TRAN;";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new
                {
                    Now = _timeService.GetUtcNow(),
                    DefaultTimezoneId = defaultTimezoneId,
                    EndOfShiftThreshold = endOfShiftThreshold
                });
            }
        }

        public async Task<(bool isLock, Call call)> GetCallWithTryLock(int companyId, int surveyId, int interviewId, CallLockMode lockMode, CallMode callMode)
        {
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var parameters = new DynamicParameters();
                parameters.Add("@SurveyID", surveyId, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@InterviewID", interviewId, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@LockMode", lockMode, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@GetLiveCall", callMode, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@ReturnValue", DbType.Int32, direction: ParameterDirection.ReturnValue);

                var call = await connection.QuerySingleOrDefaultAsync<ExtendedCall>("BvSpCall_Get", parameters, commandType: CommandType.StoredProcedure);
                var lockCount = parameters.Get<int>("@ReturnValue");

                if (call == null)
                    return (false, (Call)null);

                return (lockCount > 0, ConvertFromExtendedCallToCall(call));
            }
        }

        public async Task<Call> GetCallInfo(int companyId, int callId)
        {
            const string query = "EXEC BvSpCall_GetInfo @CallID";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return ConvertFromExtendedCallToCall(await connection.QuerySingleOrDefaultAsync<ExtendedCall>(query, new
                {
                    CallID = callId
                }));
            }
        }

        public async Task<int> GetLoggedInCallResourceCount(int companyId, int resourceId, int surveyId)
        {
            const string query = "EXEC BvSpAssignment_IsLoggedIn @ResourceId, @SurveyId";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.ExecuteScalarAsync<int>(query, new { ResourceId = resourceId, SurveyId = surveyId });
            }
        }

        public async Task ReleaseCall(int companyId, int surveyId, int interviewId)
        {
            const string query = "EXEC BvSpReleaseCall @SurveySID, @InterviewID";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                await connection.ExecuteAsync(query, new
                {
                    SurveySID = surveyId,
                    InterviewID = interviewId
                });
            }
        }

        private static Call ConvertFromExtendedCallToCall(ExtendedCall extendedCall)
        {
            return new Call
            {
                Id = extendedCall.callid,
                SurveyId = extendedCall.SurveySID,
                InterviewId = extendedCall.iid,
                TimeInShift = extendedCall.TimeInShift,
                TimeToExpire = extendedCall.TimeToExpire,
                Priority = extendedCall.Priority,
                AppointmentId = extendedCall.ApptID,
                ResourceType = extendedCall.Resource_Type,
                RuleNumber = extendedCall.RuleNumber,
                OldPriority = extendedCall.OldPriority,
                ConditionValue = extendedCall.ConditionValue,
                CellId = extendedCall.CellId,
                DialType = extendedCall.DialTypeId,
                Type = extendedCall.Type,
                DialerId = extendedCall.DialerId,
                ActiveDialId = extendedCall.ActiveDialId,
                CallState = extendedCall.CallState,
                ShiftId = extendedCall.ShiftID,
                Resource = extendedCall.Resource
            };
        }

        public async Task AddCallAsync(int companyId, CallCenterInfo callCenter, WorkflowEngine.Models.CallInfo call, int extendedStatus, OperationType operationType, int fcdBehaviorAlgorithm)
        {
            const string query = @"EXEC [dbo].[BvSpSvySch_Insert] @ID, @ApptID, @SurveySID, @InterviewID, @CallState, @ShiftTypeID, @Priority, @TimeInShift, 
                @ExpireTime, @Resource, @RuleNumber, @DefaultTimeZoneID, @FcdBehaviorAlgorithm, @transientState, @DialTypeId, @Type, @DialerId, @ActiveDialId, @CallTZ";
            const string getShiftTypeQuery = @"SELECT ShiftTypeId FROM BvShiftZones WHERE ID=@ShiftTypeID";
            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                //Need to convert BvShiftZoneId to BvShiftTypeId
                var shiftType = await connection.ExecuteScalarAsync<int>(getShiftTypeQuery, new {ShiftTypeID = call.ShiftId});
                await WriteContextInfo(connection, 0, operationType, callCenter.Id, extendedStatus);
                await connection.ExecuteAsync(query, new
                {
                    ID = call.Id,
                    ApptID = call.AppointmentId,
                    SurveySID = call.SurveyId,
                    InterviewID = call.InterviewId,
                    CallState = (int)call.CallState,
                    ShiftTypeID = shiftType == 0 ? call.ShiftId : shiftType,
                    Priority = call.Priority,
                    TimeInShift = call.TimeInShift,
                    ExpireTime = call.TimeToExpire,
                    Resource = call.Resource,
                    RuleNumber = call.RuleNumber,
                    DefaultTimeZoneID = callCenter.LocalTimezoneId,
                    FcdBehaviorAlgorithm = fcdBehaviorAlgorithm,
                    transientState = extendedStatus,
                    DialTypeId = (int)call.DialType,
                    Type = (int)call.Type,
                    DialerId = call.DialerId,
                    ActiveDialId = call.ActiveDialId,
                    CallTZ = (int?)null
                });
            }
        }

        public async Task WriteContextInfo(IDbConnection connection, int operationId, OperationType operationType, int callcenterId, int its = 0, Confirmit.NetCore.Cati.Framework.Common.DialingMode dialMode = 0)
        {
            //in some cases we pass NotDefined=-1 to ITS 
            its = its == -1 ? 0 : its;
            var query = string.Format(
                @"DECLARE @Context VARBINARY(128)
                SET @Context = CONVERT(VARBINARY(128), '{0},{1},{2},{3},{4}')
                SET CONTEXT_INFO @Context", its, operationId, (int)operationType, callcenterId, (int)dialMode);
            await connection.ExecuteAsync(query, CommandType.Text);
        }
    }
}
