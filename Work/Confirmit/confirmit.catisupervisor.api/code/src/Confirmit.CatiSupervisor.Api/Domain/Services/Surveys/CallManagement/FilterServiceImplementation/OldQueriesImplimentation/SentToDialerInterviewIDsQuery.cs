using Confirmit.CatiSupervisor.Api.Common.Enums;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation
{
    internal class SentToDialerInterviewIDsQuery : ScheduledInterviewIDsQuery
    {
        public SentToDialerInterviewIDsQuery(int surveyId, int stateGroup)
            : base(surveyId, stateGroup)
        {
        }

        protected override string GetWhereClause(TableTypes tableType)
        {
            return "WHERE BvCall.SurveySID = " + m_SurveySid + @" AND BvCall.CallState = -2";
        }
    }
}
