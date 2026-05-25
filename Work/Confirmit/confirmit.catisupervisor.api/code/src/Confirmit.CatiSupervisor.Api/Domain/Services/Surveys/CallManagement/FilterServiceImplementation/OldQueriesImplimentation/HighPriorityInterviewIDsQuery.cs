using System;
using System.Text;

using Confirmit.CatiSupervisor.Api.Common.Enums;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation
{
    internal class HighPriorityInterviewIDsQuery : ScheduledInterviewIDsQuery
    {
        public HighPriorityInterviewIDsQuery(int surveyId, int stateGroupID)
            : base(surveyId, stateGroupID)
        {
        }

        protected override string GetFromClause(TableTypes tableType)
        {
            return new StringBuilder("FROM [dbo].[GetHighPriorityCalls]( ").
                Append(m_SurveySid).
                Append(",'").
                Append(DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss")).
                Append("', 20) AS BvCall").ToString();
        }
    }
}
