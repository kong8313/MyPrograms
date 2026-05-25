using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation
{
    internal class AvailableNowIDsQuery : ScheduledInterviewIDsQuery
    {
        public AvailableNowIDsQuery(int surveySID, int statrGroupID) : base(surveySID, statrGroupID)
        {
        }
        
        protected override string AddActiveShiftTypeZoneTable()
        {
            return "INNER JOIN BvActiveShiftTypeZone BvShift ON BvShift.Id = BvCall.ShiftTypeID AND BvShift.SurveyId = BvCall.SurveySID";
        }
        
        protected override string GetWhereClause(TableTypes tableType)
        {
            return $@"WHERE BvCall.SurveySID = {m_SurveySid} AND BvCall.CallState = {(int)CallState.Scheduled} AND BvCall.TimeInShift <= GETUTCDATE()";
        }
    }
}