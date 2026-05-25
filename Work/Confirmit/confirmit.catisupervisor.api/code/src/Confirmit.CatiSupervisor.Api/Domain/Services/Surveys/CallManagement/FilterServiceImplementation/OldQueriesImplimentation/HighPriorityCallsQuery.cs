using Confirmit.CatiSupervisor.Api.Common.Enums;
using System;
using System.Text;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation
{
    internal class HighPriorityCallsQuery : ScheduledCallsQuery
    {
        public HighPriorityCallsQuery(int surveyId, int stateGroupID)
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
