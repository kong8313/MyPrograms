using Confirmit.CatiSupervisor.Api.Common.Enums;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation
{
    internal class SentToDialerCallsQuery : ScheduledCallsQuery
    {
        public SentToDialerCallsQuery(int surveyId, int stateGroupID)
            : base(surveyId, stateGroupID)
        { }

        protected override string GetWhereClause(TableTypes tableType)
        {
            return "WHERE BvCall.SurveySID = " + m_SurveySid + @" AND BvCall.CallState = -2";
        }
    }
}
