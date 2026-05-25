using Confirmit.CatiSupervisor.Api.Common.Enums;
using ManagementMultimodeInstance;
using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation
{
    /// <summary>
    /// Column mapping information consolidating all details about a column
    /// </summary>
    public class ColumnMappingInfo
    {
        /// <summary>
        /// Search column name
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// Database column name or its replacement for queries
        /// </summary>
        public string DbColumnName { get; set; }

        /// <summary>
        /// Table type that contains this column
        /// </summary>
        public TableTypes TableType { get; set; } = TableTypes.Interview;

        /// <summary>
        /// Variable type for the column
        /// </summary>
        public VariableTypes VariableType { get; set; } = VariableTypes.Integer;
    }

    /// <summary>
    /// Base class for OData converters with common functionality
    /// </summary>
    public abstract class ODataConverterBase
    {
        protected static readonly Dictionary<string, ColumnMappingInfo> ColumnMapping =
            new Dictionary<string, ColumnMappingInfo>(StringComparer.OrdinalIgnoreCase);

        static ODataConverterBase()
        {
            AddMapping("interviewId", "InterviewID", TableTypes.Interview, VariableTypes.Integer, "ID");
            AddMapping("telephoneNumber", "TelephoneNumber", TableTypes.Interview, VariableTypes.String);
            AddMapping("respondentName", "RespondentName", TableTypes.Interview, VariableTypes.String);
            AddMapping("stateName", "StateName", TableTypes.Interview, VariableTypes.String);
            AddMapping("surveyId", "SurveyId", TableTypes.Interview, VariableTypes.Integer);
            AddMapping("dialingMode", "DialingMode", TableTypes.Interview, VariableTypes.String);
            AddMapping("dialTypeName", "DialTypeName", TableTypes.Interview, VariableTypes.String);
            AddMapping("dialTypeId", "DialTypeId", TableTypes.Interview, VariableTypes.Integer);
            AddMapping("timeToCall", "TimeToCall", TableTypes.Call, VariableTypes.Date, "TimeInShift");
            AddMapping("expireTime", "ExpireTime", TableTypes.Call, VariableTypes.Date);
            AddMapping("priority", "Priority", TableTypes.Call, VariableTypes.Integer);
            AddMapping("lastInterviewerName", "LastInterviewerName", TableTypes.Person, VariableTypes.String, "Name");
            AddMapping("lastInterviewerId", "LastInterviewerId", TableTypes.Person, VariableTypes.Integer, "InterviewerID");
            AddMapping("extendedStatusName", "ExtendedStatusName", TableTypes.Interview, VariableTypes.String, "TransientState");
            AddMapping("extendedStatusId", "ExtendedStatusId", TableTypes.Interview, VariableTypes.Integer, "TransientState");
            AddMapping("assignedResourceName", "AssignedResourceName", TableTypes.Resource, VariableTypes.String, "Name");
            AddMapping("assignedResourceId", "AssignedResourceId", TableTypes.Appointment, VariableTypes.Integer);
            AddMapping("timezoneName", "TimezoneName", TableTypes.Timezone, VariableTypes.String);
            AddMapping("timezoneId", "TimezoneID", TableTypes.Timezone, VariableTypes.Integer, "ID");
            AddMapping("callAttemptsCount", "CallAttemptsCount", TableTypes.Interview, VariableTypes.Integer, "CallAttemptCount");
            AddMapping("shiftType", "ShiftType", TableTypes.ShiftType, VariableTypes.Integer, "ShiftTypeID");
            AddMapping("timeOfLastCall", "TimeOfLastCall", TableTypes.Interview, VariableTypes.Date, "LastCallTime");
            AddMapping("appointmentTime", "AppointmentTime", TableTypes.Appointment, VariableTypes.Date, "Time");
            AddMapping("appointmentExpiration", "AppointmentExpiration", TableTypes.Appointment, VariableTypes.Date, "ExpTime");
            AddMapping("callState", "CallState", TableTypes.Call, VariableTypes.Integer);
            AddMapping("reviewStatus", "ReviewStatus", TableTypes.Interview, VariableTypes.String);
            AddMapping("callId", "CallID", TableTypes.Call, VariableTypes.Integer);
        }

        internal static void AddMapping(
            string jsonProperty,
            string dbColumn,
            TableTypes tableType,
            VariableTypes varType,
            string replacementField = null
        )
        {
            string finalColumnName = replacementField ?? dbColumn;

            ColumnMapping[jsonProperty] = new ColumnMappingInfo
            {
                Name = dbColumn,
                DbColumnName = finalColumnName,
                TableType = tableType,
                VariableType = varType
            };

            if (!string.Equals(jsonProperty, dbColumn, StringComparison.OrdinalIgnoreCase))
            {
                ColumnMapping[dbColumn] = new ColumnMappingInfo
                {
                    Name = dbColumn,
                    DbColumnName = finalColumnName,
                    TableType = tableType,
                    VariableType = varType
                };
            }
        }

        public static ColumnMappingInfo TryGetColumnMapping(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return null;

            if (ColumnMapping.TryGetValue(propertyName, out var mappingInfo))
            {
                return mappingInfo;
            }

            return null;
        }

        public static string MapJsonPropertyToColumnName(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName))
                return propertyName;

            if (ColumnMapping.TryGetValue(propertyName, out var mappingInfo))
            {
                return mappingInfo.Name;
            }

            return propertyName;
        }

        public static TableTypes GetTableTypeForColumn(string columnName)
        {
            return ColumnMapping.TryGetValue(columnName, out var mappingInfo)
                ? mappingInfo.TableType
                : TableTypes.Interview; // Default to Interview table
        }

        public static VariableTypes GetVariableTypeForColumn(string columnName)
        {
            return ColumnMapping.TryGetValue(columnName, out var mappingInfo)
                ? mappingInfo.VariableType
                : VariableTypes.Integer; // Default to Integer
        }

        public static bool NeedsCastForOperation(VariableTypes variableType, FilterOperator filterOperator)
        {
            // Usually we need casting for numeric operations on non-string fields
            return variableType != VariableTypes.String
                && (
                    filterOperator == FilterOperator.Equal
                    || filterOperator == FilterOperator.NotEqual
                    || filterOperator == FilterOperator.Bigger
                    || filterOperator == FilterOperator.BiggerEqual
                    || filterOperator == FilterOperator.Less
                    || filterOperator == FilterOperator.LessEqual
                );
        }

        /// <summary>
        /// Converts SqlDataType enumeration to search column type enumeration.
        /// We use this method for constructing search column in grid according
        /// data type of column in data source.
        /// </summary>
        /// <param name="dataType"></param>
        /// <returns></returns>
        public static VariableTypes GetSearchTypeFromDataType(SqlDataType dataType)
        {
            VariableTypes result = VariableTypes.String;
            switch (dataType)
            {
                case SqlDataType.BigInt:
                case SqlDataType.Int:
                case SqlDataType.TinyInt:
                case SqlDataType.SmallInt:
                    result = VariableTypes.Integer;
                    break;
                case SqlDataType.Decimal:
                case SqlDataType.Float:
                case SqlDataType.Real:
                case SqlDataType.Numeric:
                    result = VariableTypes.Decimal;
                    break;
                case SqlDataType.Date:
                case SqlDataType.DateTime:
                case SqlDataType.DateTime2:
                case SqlDataType.DateTimeOffset:
                case SqlDataType.SmallDateTime:
                    result = VariableTypes.Date;
                    break;
                default:
                    // the rest of types we treat as Text columns
                    break;
            }

            return result;
        }
    }
}
