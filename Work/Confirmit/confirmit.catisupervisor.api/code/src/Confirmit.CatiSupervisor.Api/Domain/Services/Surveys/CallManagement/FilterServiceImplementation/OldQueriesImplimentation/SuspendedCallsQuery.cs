using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.SqlFilterImplementation;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation
{
    class SuspendedCallsQuery : SuspendedInterviewIDsQuery
    {
        private readonly string _replicationTable;
        private string _additionalSelectParameters = string.Empty;

        public SuspendedCallsQuery(int surveySID, int stateGroupID)
            : base(surveySID, stateGroupID)
        {
            _replicationTable = base.ReplicatedTable;
            _stateGroupID = stateGroupID;
        }

        public override string ToString()
        {
            var query =
                    $@"create table #ids(id int primary key, i int identity(1, 1))
                    insert into #ids {base.ToString()} SELECT {_additionalSelectParameters}
                    {SqlHints.Recompile}
                    ISNULL(BvInterview.ID, CFInterview.respid) AS InterviewId,
                    BvSurvey.[Name] AS SurveyId,
                    BvCall.[ID] AS CallId,
                    ISNULL(BvInterview.TelephoneNumber, '' ) AS TelephoneNumber,
                    ISNULL(BvInterview.RespondentName, '' ) AS RespondentName,
                    CAST(BvInterview.[DialingMode] AS int) AS DialingMode,
                    BvDialType.[Name] as DialTypeName,
                    CAST(BvInterview.DialTypeId as int) AS DialTypeId,
                    NULL AS TimeToCall,
                    BvCall.[Priority] AS Priority,
                    ISNULL(BvPerson.[Name], '' ) AS LastInterviewerName,
                    BvPerson.[SID] AS LastInterviewerId,
                    ISNULL(BvState.Name, '' ) AS ExtendedStatusName,
                    BvInterview.TransientState AS ExtendedStatusId,
                    ISNULL(BvViewPersonAndGroup.[Name], '') AS AssignedResourceName,
                    BvViewPersonAndGroup.[SID] AS AssignedResourceId,
                    ISNULL(BvTimezone.[Name], '' ) AS TimezoneName,
                    BvTimezone.[ID] AS TimezoneId,
                    ISNULL(CFinterview.[CallAttemptCount], 0) AS CallAttemptsCount,
                    ISNULL(BvShiftType.[Name], CASE WHEN BvCall.[ShiftTypeID] = {(int)CallShiftType.None} THEN 'None' WHEN BvCall.[ShiftTypeID] <= 0 THEN 'Any Valid' ELSE NULL END ) AS ShiftType,
                    CASE WHEN BvCall.[ShiftTypeID] > 0 OR BvCall.[ShiftTypeID] = {(int)CallShiftType.None} THEN BvCall.[ShiftTypeID] ELSE {(int)CallShiftType.AnyValid} END AS ShiftTypeId,
                    CASE BvInterview.[LastCallTime]  WHEN '1899-12-30 00:00:00.000' THEN NULL ELSE BvInterview.[LastCallTime] END AS TimeOfLastCall,
                    NULL AS AppointmentTime,
                    NULL AS AppointmentExpiration,
                    CASE BvCall.[ExpireTime] WHEN '9999-01-01 00:00:00.000' THEN NULL ELSE BvCall.[ExpireTime] END AS ExpireTime,
                    CAST(BvInterview.[ReviewStatus] AS int) AS ReviewStatus,
                    BvCall.[CallState]
                    FROM #ids
                    LEFT JOIN BvInterview on #ids.id = BvInterview.id and BvInterview.SurveySID = {m_SurveySid}
                    LEFT JOIN BvSurvey ON BvSurvey.SID = BvInterview.SurveySID
                    LEFT JOIN BvSvySchedule AS BvCall on BvInterview.[ID] = BvCall.InterviewID AND BvCall.SurveySID = {m_SurveySid}
                    INNER JOIN BvState ON BvState.StateID = BvInterview.TransientState AND BvState.StateGroupID = {_stateGroupID}
                    LEFT JOIN BvTimezone ON BvTimezone.ID = BvInterview.TimezoneID
                    LEFT JOIN BvDialType ON BvDialType.[ID] = BvInterview.DialTypeId
                    LEFT JOIN BvPerson ON BvPerson.[SID] = BvInterview.LastCallPersonSID
                    LEFT JOIN BvShiftZones ON BvShiftZones.[ID] = BvCall.ShiftTypeID  
                    LEFT JOIN BvShiftType ON BvShiftType.ObjectID = BvShiftZones.ShiftTypeID
                    LEFT JOIN BvViewPersonAndGroup ON BvViewPersonAndGroup.SID = BvCall.ExplicitSID
                    LEFT JOIN {_replicationTable} CFinterview ON CFinterview.respid = #ids.[ID] ORDER BY #ids.i";
            return query;
        }

        public override void AddSelectParameter(ReplicatedColumn[] selectedColumns)
        {
            var selectClause = GenerateStringForAditionalSelectParameters(selectedColumns);

            _additionalSelectParameters = selectClause.ToString();

            if (selectClause.Length > 0)
                _additionalSelectParameters += ", ";
        }
    }
}
