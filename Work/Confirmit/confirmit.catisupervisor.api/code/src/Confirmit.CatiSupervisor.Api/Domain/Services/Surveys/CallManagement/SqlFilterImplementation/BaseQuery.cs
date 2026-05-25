using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Text;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.SqlFilterImplementation
{
    public abstract class BaseQuery
    {
        protected const string FilterCanNotBeApplied = "Filter can not be applied. It references the variables that are not available in the selected state.";
        private string paging = String.Empty;
        protected string orderByData = String.Empty;
        protected SortingType sortingType = SortingType.Asc;
        private SqlFilter filter;
        private string selectClause;
        private ReplicatedColumn[] selectColumns;

        internal string SelectClause
        {
            set { selectClause = value; }
        }

        private TableTypes m_UsedTables = 0;
        private TableTypes[] m_BasedTables;
        protected int m_SurveySid;
        protected int m_stateGroupID;


        protected BaseQuery(TableTypes basedTables, int surveySid, int stateGroupId)
        {
            m_BasedTables = new[] { basedTables };
            m_SurveySid = surveySid;
            m_stateGroupID = stateGroupId;
        }
        protected BaseQuery(TableTypes[] basedTables, int surveySid, int stateGroupId)
        {
            m_BasedTables = basedTables;
            m_SurveySid = surveySid;
            m_stateGroupID = stateGroupId;
        }
        protected BaseQuery(TableTypes[] basedTables, int surveySid)
        {
            m_BasedTables = basedTables;
            m_SurveySid = surveySid;
        }


        private string GetSqlQueryForSurvey(int surveyId)
        {
            string additionalWhereZone = filter == null ? String.Empty : filter.ToString();

            if (!String.IsNullOrEmpty(additionalWhereZone))
            {
                additionalWhereZone = $" AND {additionalWhereZone}";
            }

            var sql = $@"
                {SqlHints.Recompile}

                FROM BvInterview
                LEFT JOIN BvSurvey ON BvSurvey.SID = BvInterview.SurveySID
                LEFT JOIN BvSvySchedule AS BvCall ON BvCall.InterviewId = BvInterview.ID AND BvCall.SurveySID = BvInterview.SurveySID
                LEFT JOIN BvState ON BvState.StateID = BvInterview.TransientState AND BvState.StateGroupID = BvSurvey.StateGroupID
                LEFT JOIN BvAppointment ON BvCall.ApptID = BvAppointment.[ID] AND BvAppointment.State = 1
                LEFT JOIN BvTimezone ON BvTimezone.[ID] = BvInterview.TimezoneID  
                LEFT JOIN BvShiftZones ON BvShiftZones.[ID] = BvCall.ShiftTypeID  
                LEFT JOIN BvShiftType ON  BvShiftType.ObjectID = BvShiftZones.ShiftTypeID  
                LEFT JOIN BvViewPersonAndGroup ON BvViewPersonAndGroup.SID = BvCall.ExplicitSID
                LEFT JOIN BvDialType ON BvDialType.[ID] = BvInterview.DialTypeId
                LEFT JOIN BvPerson ON BvPerson.[SID] = BvInterview.LastCallPersonSID 
                LEFT JOIN BvReplicatedData_{surveyId} CFinterview ON CFinterview.respid = BvInterview.ID
                WHERE 
	                BvInterview.SurveySID = {surveyId} {additionalWhereZone}";

            return sql;
        }
        public string GetBaseSelect()
        {
            var select = @"
SELECT 
    ISNULL(BvInterview.ID, 0) AS InterviewId,
    ISNULL(BvSurvey.[Name], '') AS SurveyId,
    ISNULL(BvCall.[ID], 0) AS CallId,
    ISNULL(BvInterview.TelephoneNumber, '') AS TelephoneNumber,
    ISNULL(BvInterview.RespondentName, '') AS RespondentName,
    CAST(ISNULL(BvInterview.[DialingMode], 0) AS int) AS DialingMode,
    ISNULL(BvDialType.[Name], '') as DialTypeName,
    CAST(ISNULL(BvInterview.DialTypeId, 0) as int) AS DialTypeId,
    CASE BvCall.[TimeInShift] WHEN '1899-12-30 00:00:00.000' THEN NULL ELSE BvCall.[TimeInShift] END AS TimeToCall,
    ISNULL(BvCall.[Priority], 0) AS Priority,
    ISNULL(BvPerson.[Name], '') AS LastInterviewerName,
    ISNULL(BvPerson.[SID], 0) AS LastInterviewerId,
    ISNULL(BvState.Name, '') AS ExtendedStatusName,
    ISNULL(BvInterview.TransientState, 0) AS ExtendedStatusId,
    ISNULL(BvViewPersonAndGroup.[Name], '') AS AssignedResourceName,
    ISNULL(BvViewPersonAndGroup.[SID], 0) AS AssignedResourceId,
    ISNULL(BvTimezone.[Name], '') AS TimezoneName,
    ISNULL(BvTimezone.[ID], 0) AS TimezoneId,
    ISNULL(CFinterview.[CallAttemptCount], 0) AS CallAttemptsCount,
    ISNULL(BvShiftType.[Name], CASE WHEN ISNULL(BvCall.[ShiftTypeID], -2147483648) = -2147483648 THEN 'None' WHEN ISNULL(BvCall.[ShiftTypeID], 0) <= 0 THEN 'Any Valid' ELSE NULL END) AS ShiftType,
    CASE WHEN ISNULL(BvCall.[ShiftTypeID], 0) > 0 THEN BvCall.[ShiftTypeID] ELSE NULL END AS ShiftTypeId,
    ISNULL(BvInterview.LastCallTime, GETDATE()) AS TimeOfLastCall,
    ISNULL(BvAppointment.Time, NULL) AS AppointmentTime,
    ISNULL(BvAppointment.ExpTime, NULL) AS AppointmentExpiration,
    ISNULL(BvAppointment.[ContactName], '') AS ContactName,
    CASE BvCall.[ExpireTime] WHEN '9999-01-01 00:00:00.000' THEN NULL ELSE BvCall.[ExpireTime] END AS ExpireTime,
    CAST(ISNULL(BvInterview.[ReviewStatus], 0) AS int) AS ReviewStatus,
    ISNULL(BvCall.[CallState], 0) AS CallState
";
            return select;
        }
        public override string ToString()
        {
            var baseTableType = ChooseBase();
            var joinClause = CreateJoin(baseTableType);

            var baseQuery = new StringBuilder("SELECT")
                .Append(Environment.NewLine)
                .Append(GetFullSelectClause(baseTableType))
                .Append(Environment.NewLine)
                .Append(GetFromClause(baseTableType))
                .Append(Environment.NewLine)
                .Append(joinClause)
                .Append(Environment.NewLine)
                .Append(GetFullWhereClause(baseTableType))
                .Append(Environment.NewLine)
                .Append(GetOrderByClause(baseTableType))
                .ToString();

            var tt = new StringBuilder(GetBaseSelect())
                .Append(Environment.NewLine)
                .Append(GetSqlQueryForSurvey(m_SurveySid))
                .ToString();

            return baseQuery;
        }

        public static implicit operator string(BaseQuery query)
        {
            return query.ToString();
        }

        protected StringBuilder GenerateStringForAditionalSelectParameters(ReplicatedColumn[] selectColumns)
        {
            var selectClause = new StringBuilder();
            bool first = true;
            foreach (var column in selectColumns)
            {
                if (!first)
                {
                    selectClause.Append(", ");
                }
                else
                {
                    first = false;
                }

                // we need to put Confirmit valiables columns in brackets to avoid problems with reserved sql words
                // we need to double quotas symbols in the names to avoid sql-injections
                string selectDataInBrackets = String.Format("[{0}]", DoubleQuotas(column.Name));
                string selectAliasInBrackets = String.Format("[{0}]", DoubleQuotas(column.Alias));

                //all confirmit variables are in CFInterview table
                selectClause.Append("CFInterview.").Append(selectDataInBrackets)
                    .Append(" AS ").Append((column.Alias == String.Empty ? selectDataInBrackets : selectAliasInBrackets));
            }

            return selectClause;
        }

        /// <summary>
        /// Add some confirmit parameters for output with aliases
        /// </summary>
        /// <param name="selectColumns">shouldn't be null. array columns for output</param>
        virtual public void AddSelectParameter(ReplicatedColumn[] selectColumns)
        {
            if (selectColumns == null)
                throw new ArgumentNullException("selectColumns");

            this.selectColumns = selectColumns;
        }

        /// <summary>
        /// Doubles every quota occurrence in the input string
        /// </summary>
        /// <param name="inputString">String to process</param>
        /// <returns>String with doubled quotas</returns>
        private string DoubleQuotas(string inputString)
        {
            return inputString.Replace("'", "''");
        }

        private TableTypes ChooseBase()
        {
            var baseTable = m_BasedTables[0];
            foreach (var table in m_BasedTables)
            {
                if ((table & m_UsedTables) == table)
                {
                    baseTable = table;
                    break;
                }
            }

            return baseTable;
        }

        private string CreateJoin(TableTypes baseTable)
        {
            var result = String.Empty;
            var necessaryFusionTables = m_UsedTables & (~baseTable);

            result += AddJoinOnInterviewTable() + Environment.NewLine;

            result += AddJoinOnAppointmentTable(baseTable) + Environment.NewLine;

            result += AddJoinOnCallTable(baseTable) + Environment.NewLine;

            result += AddJoinOnResourceTable() + Environment.NewLine;

            result += AddJoinOnCFVariablesTable() + Environment.NewLine;

            result += AddJoinOnStateTable() + Environment.NewLine;

            result += AddJoinOnTimezoneTable() + Environment.NewLine;

            result += AddJoinOnInnerShiftType() + Environment.NewLine;

            result += AddJoinOnPersonTable() + Environment.NewLine;

            result += AddActiveShiftTypeZoneTable() + Environment.NewLine;

            result += AddJoinOnShiftTypeTable() + Environment.NewLine;

            result += AddJoinOnDialTypeTable() + Environment.NewLine;

            return result;
        }

        /// <summary>
        /// Method check if all necessary joins is existed.
        /// And add missing joins
        /// </summary>
        /// <param name="necessaryFusionTables">used in query tables</param>
        virtual public void AddMissingJoin(TableTypes necessaryFusionTables)
        {
            const TableTypes suportedTables = TableTypes.Appointment |
                                              TableTypes.Call |
                                              TableTypes.Interview |
                                              TableTypes.ShiftType |
                                              TableTypes.Resource |
                                              TableTypes.CFVariables |
                                              TableTypes.Expression |
                                              TableTypes.State |
                                              TableTypes.Timezone |
                                              TableTypes.InnerShiftType |
                                              TableTypes.Person;

            if (((~suportedTables) & necessaryFusionTables) != 0)
            {
                throw new IndexOutOfRangeException(String.Format(
                    "At this time only next table types are supported: {0}. But next types are used: {1}",
                    suportedTables,
                    necessaryFusionTables));
            }

            if ((necessaryFusionTables & TableTypes.Resource) != 0)
            {
                necessaryFusionTables |= TableTypes.Call;
            }

            if ((necessaryFusionTables & TableTypes.Person) != 0)
            {
                necessaryFusionTables |= TableTypes.Interview;
            }

            m_UsedTables |= necessaryFusionTables;
        }

        virtual protected string AddJoinOnAppointmentTable(TableTypes baseTable)
        {
            return String.Empty;
        }

        virtual protected string AddJoinOnCallTable(TableTypes baseTable)
        {
            return String.Empty;
        }

        virtual protected string AddJoinOnShiftTypeTable()
        {
            return String.Empty;
        }

        virtual protected string AddJoinOnResourceTable()
        {
            return String.Empty;
        }

        virtual protected string AddJoinOnCFVariablesTable()
        {
            return String.Empty;
        }

        virtual protected string AddJoinOnInterviewTable()
        {
            return String.Empty;
        }

        virtual protected string AddJoinOnStateTable()
        {
            return String.Empty;
        }

        virtual protected string AddJoinOnTimezoneTable()
        {
            return String.Empty;
        }

        virtual protected string AddJoinOnInnerShiftType()
        {
            return String.Empty;
        }

        virtual protected string AddJoinOnPersonTable()
        {
            return String.Empty;
        }

        virtual protected string AddActiveShiftTypeZoneTable()
        {
            return String.Empty;
        }
        virtual protected string AddJoinOnDialTypeTable()
        {
            return String.Empty;
        }
        protected abstract string GetSelectClause(TableTypes tableType);
        protected abstract string GetFromClause(TableTypes tableType);
        protected abstract string GetWhereClause(TableTypes tableType);

        protected virtual string MapNameToColumnName(string name, TableTypes baseTableType, out TableTypes tableType)
        {
            if (ConfirmitVariablesHelper.IsComfirmitVariableAlias(name))
            {
                tableType = TableTypes.CFVariables;
                return String.Format("CFInterview.[{0}]", ConfirmitVariablesHelper.ExtractNameFromConfirmitVariableAlias(name));
            }

            switch (name)
            {
                case "ID":
                    tableType = TableTypes.Interview;
                    return "BvInterview.ID";
                case "AttemptNumber":
                    tableType = TableTypes.CFVariables;
                    return "CFinterview.CallAttemptCount";
                case "StateName":
                    tableType = TableTypes.Interview | TableTypes.State;
                    return "BvState.Name";
                case "RespondentName":
                    tableType = TableTypes.Interview;
                    return "BvInterview.RespondentName";
                case "ReviewStatus":
                    tableType = TableTypes.Interview;
                    return "BvInterview.ReviewStatus";
                case "DialTypeId":
                    tableType = TableTypes.Interview;
                    return "BvInterview.DialTypeId";
                case "TelephoneNumber":
                    tableType = TableTypes.Interview;
                    return "BvInterview.TelephoneNumber";
                case "TimezoneName":
                    tableType = TableTypes.Timezone;
                    return "BvTimezone.Name";
                case "ExpireTime":
                    tableType = TableTypes.Call;
                    return "BvCall.ExpireTime";
                case "LastCallTime":
                    tableType = TableTypes.Interview;
                    return "BvInterview.LastCallTime";
                case "DialingMode":
                    tableType = TableTypes.Interview;
                    return "BvInterview.DialingMode";
                case "ExpTime":
                    tableType = TableTypes.Appointment;
                    return "BvAppointment.ExpTime";
                case "ApptTime":
                    tableType = TableTypes.Appointment;
                    return "BvAppointment.Time";
                case "CallState":
                    tableType = TableTypes.Call;
                    return "BvCall.CallState";
                case "ShiftType":
                    tableType = TableTypes.ShiftType;
                    return "ShiftType";
                case "LastInterviewerName":
                    tableType = TableTypes.Person;
                    return "Name";
                case "Time":
                    tableType = TableTypes.Call;
                    return "BvCall.TimeInShift";

                default:
                    tableType = TableTypes.CFVariables;
                    return String.Format("CFInterview.[{0}]", name);
            }
        }

        private string GetFullSelectClause(TableTypes tableType)
        {
            if (!String.IsNullOrEmpty(selectClause))
                return selectClause;

            var result = GetSelectClause(tableType);
            var additionalSelect = String.Empty;

            if (selectColumns != null)
            {
                additionalSelect = GenerateStringForAditionalSelectParameters(selectColumns).ToString();
            }

            if ((result.Length > 0) &&
                (additionalSelect.Length > 0))
            {
                result += ", ";
            }

            return result + additionalSelect;
        }

        private string GetFullWhereClause(TableTypes tableType)
        {
            var result = GetWhereClause(tableType);
            string additionalWhereZone = filter == null ? String.Empty : filter.ToString();

            if (String.IsNullOrEmpty(additionalWhereZone))
            {
                return result;
            }

            if (result.Length == 0)
            {
                result += "WHERE ";
            }
            else
            {
                result += " AND ";
            }

            return result + additionalWhereZone;
        }

        public void AddWhereParameter(SqlFilter filter)
        {
            this.filter = filter;
        }

        protected virtual string GetOrderByClause(TableTypes baseTableType)
        {
            if (orderByData == String.Empty)
                return String.Empty;

            return GetOrderBy(baseTableType);
        }

        protected string GetOrderBy(TableTypes baseTableType)
        {
            TableTypes tableType;
            var result = "ORDER BY " + MapNameToColumnName(orderByData, baseTableType, out tableType) + " " +
                         sortingType.ToString();

            if (orderByData != "ID" && orderByData != "InterviewID")
                result += ", " + MapNameToColumnName("ID", baseTableType, out tableType);

            return result;
        }


        protected string ReplicatedTable
        {
            get { return ReplicationSchemaService.GetDestinationTableName(m_SurveySid); }
        }
    }
}