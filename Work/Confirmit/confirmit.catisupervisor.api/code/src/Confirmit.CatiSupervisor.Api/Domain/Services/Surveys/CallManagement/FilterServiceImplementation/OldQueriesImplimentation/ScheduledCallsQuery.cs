
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.SqlFilterImplementation;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation
{
    internal class ScheduledCallsQuery : ScheduledInterviewIDsQuery
    {
        private readonly string _replicationTable;
        private string _additionalSelectParameters = string.Empty;

        public ScheduledCallsQuery(int surveySID, int stateGroupID)
            : base(surveySID, stateGroupID)
        {
            _replicationTable = base.ReplicatedTable;
        }

        public override string ToString()
        {
            var query =
                    $@"create table #ids(id int primary key, i int identity(1, 1))
                    insert into #ids {base.ToString()} 
                    {SqlHints.Recompile}
                    SELECT {_additionalSelectParameters}
                    BvCall.[InterviewID] AS InterviewId,
                    BvSurvey.[Name] AS SurveyId,
                    BvCall.[ID] AS CallId,
                    BvCall.[Priority], 
                    CASE BvCall.[TimeInShift] WHEN '1899-12-30 00:00:00.000' THEN NULL ELSE BvCall.[TimeInShift] END AS TimeToCall,
                    CASE BvCall.[ExpireTime] WHEN '9999-01-01 00:00:00.000' THEN NULL ELSE BvCall.[ExpireTime] END AS ExpireTime, 
                    ISNULL(BvInterview.[TelephoneNumber], '' ) AS TelephoneNumber,
                    ISNULL(BvInterview.[RespondentName], '' ) AS RespondentName,
                    ISNULL(BvPerson.[Name], '' ) AS LastInterviewerName,
                    BvPerson.[SID] AS LastInterviewerId,
                    ISNULL(BvState.[Name], '') AS ExtendedStatusName,
                    BvInterview.TransientState AS ExtendedStatusId,
                    CASE BvInterview.[LastCallTime]  WHEN '1899-12-30 00:00:00.000' THEN NULL ELSE BvInterview.[LastCallTime] END AS TimeOfLastCall,
                    CAST(BvInterview.[DialingMode] AS int) AS DialingMode,
                    BvAppointment.[Time] AS AppointmentTime,
                    BvAppointment.[ContactName],
                    ISNULL(CFinterview.[CallAttemptCount], 0 ) AS CallAttemptsCount,
                    BvAppointment.[ExpTime] AS AppointmentExpiration,
                    ISNULL(BvTimezone.[Name], '' ) AS TimezoneName,
                    BvTimezone.[ID] AS TimezoneId,
                    ISNULL(BvShiftType.[Name], CASE WHEN BvCall.[ShiftTypeID] = {(int)CallShiftType.None} THEN 'None' WHEN BvCall.[ShiftTypeID] <= 0 THEN 'Any Valid' ELSE NULL END ) AS ShiftType,
                    CASE WHEN BvCall.[ShiftTypeID] > 0 OR BvCall.[ShiftTypeID] = {(int)CallShiftType.None} THEN BvCall.[ShiftTypeID] ELSE {(int)CallShiftType.AnyValid} END AS ShiftTypeId,
                    BvCall.[CallState],
                    ISNULL(BvViewPersonAndGroup.[Name], '') AS AssignedResourceName,
                    BvViewPersonAndGroup.[SID] AS AssignedResourceId,
                    CAST(BvInterview.[ReviewStatus] AS int) AS ReviewStatus,
                    BvDialType.[Name] as DialTypeName,
                    CAST(BvInterview.DialTypeId as int) AS DialTypeId
                    FROM #ids
                    inner join BvSvySchedule AS BvCall on #ids.ID = BvCall.InterviewID AND BvCall.SurveySID = {m_SurveySid}
                    INNER JOIN BvInterview ON BvInterview.SurveySID = BvCall.SurveySID AND BvCall.InterviewID = BvInterview.[ID]
                    LEFT JOIN BvSurvey ON BvSurvey.SID = BvInterview.SurveySID   
                    LEFT JOIN BvState ON BvState.StateID = BvInterview.TransientState AND BvState.StateGroupID = {_stateGroupID}
                    LEFT JOIN BvAppointment ON BvCall.ApptID = BvAppointment.[ID] AND BvAppointment.State = 1
                    LEFT JOIN BvTimezone ON BvTimezone.[ID] = BvInterview.TimezoneID  
                    LEFT JOIN BvShiftZones ON BvShiftZones.[ID] = BvCall.ShiftTypeID  
                    LEFT JOIN BvShiftType ON BvShiftType.ObjectID = BvShiftZones.ShiftTypeID  
                    LEFT JOIN BvViewPersonAndGroup ON BvViewPersonAndGroup.SID = BvCall.ExplicitSID
                    LEFT JOIN BvDialType ON BvDialType.[ID] = BvInterview.DialTypeId
                    LEFT JOIN BvPerson ON BvPerson.[SID] = BvInterview.LastCallPersonSID
                    LEFT JOIN {_replicationTable} CFinterview ON CFinterview.respid = BvCall.InterviewID ORDER BY #ids.i";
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
