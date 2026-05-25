using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.SqlFilterImplementation;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation
{
    class InterviewsStatesQuery : BaseQuery
    {
        protected int _stateGroupID;

        public InterviewsStatesQuery(int surveySID, int stateGroupID)
            : base(TableTypes.Interview, surveySID)
        {
            _stateGroupID = stateGroupID;
        }

        override protected string AddJoinOnAppointmentTable(TableTypes baseTable)
        {
            return @"LEFT JOIN BvAppointment ON BvInterview.SurveySID = BvAppointment.SurveySID
                           AND BvInterview.ID = BvAppointment.InterviewSID
                           AND BvAppointment.State = 1";
        }

        override protected string AddJoinOnCallTable(TableTypes baseTable)
        {
            return @"LEFT JOIN BvSvySchedule AS BvCall ON BvCall.InterviewID = BvInterview.ID AND 
                                     BvCall.SurveySID = BvInterview.SurveySID";
        }

        override protected string AddJoinOnShiftTypeTable()
        {
            return FilterQueryUtility.GetDefaultJoinOnShiftTypeTable();
        }

        override protected string AddJoinOnResourceTable()
        {
            return FilterQueryUtility.GetDefaultJoinOnResourceTable();
        }

        protected override string GetSelectClause(TableTypes tableType)
        {
            return "BvInterview.[ID], BvInterview.[TransientState], BvState.[Name] as StateName";
        }

        protected override string GetFromClause(TableTypes tableType)
        {
            return string.Format( @"FROM BvInterview
                  LEFT JOIN BvState ON BvState.StateID = BvInterview.TransientState 
                               AND BvState.StateGroupID = {0}", _stateGroupID);
        }

        protected override string GetWhereClause(TableTypes tableType)
        {
            return @"WHERE BvInterview.SurveySID = " + m_SurveySid;
        }

        protected override string AddJoinOnCFVariablesTable()
        {
            return string.Format(
                @"LEFT JOIN {0} CFinterview ON CFinterview.respid = BvInterview.ID",
                ReplicatedTable);
        }
    }
}
