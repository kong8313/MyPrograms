
using Confirmit.CatiSupervisor.Api.Common.Enums;
using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation
{
    class SuspendedInterviewIDsQuery : InterviewIDsQuery
    {
        public SuspendedInterviewIDsQuery(int surveySID, int stateGroupID)
            : base(surveySID, stateGroupID)
        { }

        override protected string AddJoinOnAppointmentTable(TableTypes tableType)
        {
            throw new Exception("FilterCanNotBeApplied");
        }

        protected override string GetFromClause(TableTypes tableType)
        {
            var result = base.GetFromClause(tableType);

            if (tableType == TableTypes.Interview)
                result += @" LEFT JOIN BvSvySchedule AS BvCall ON BvInterview.SurveySID = BvCall.SurveySID  AND BvInterview.[ID] = BvCall.InterviewID";
            else
                result += @" LEFT JOIN BvSvySchedule AS BvCall ON CFInterview.respid = BvCall.InterviewID AND BvCall.SurveySID = " + m_SurveySid;

            return result;
        }

        protected override string GetWhereClause(TableTypes tableType)
        {
            var result = base.GetWhereClause(tableType);

            if(string.IsNullOrEmpty(result))
                result = @"WHERE BvCall.[InterviewID] IS NULL ";
            else
                result += @"AND BvCall.[InterviewID] IS NULL ";

            if (tableType == TableTypes.Interview)
                result += @"AND BvInterview.SurveySID = " + m_SurveySid;

            return result;
        }

        protected override string AddJoinOnCallTable(TableTypes baseTable) 
        {
            throw new Exception("FilterCanNotBeApplied");
        }
    }
}