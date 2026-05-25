using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Confirmit.CatiInterviewer.Api.Common;
using Confirmit.CatiInterviewer.Api.Common.Models;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Interfaces;
using Confirmit.CatiInterviewer.Api.Services.Providers;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.Services
{
    public class InterviewListService : IInterviewListService
    {
        private const string InterviewIdColumn = "InterviewID";
        private const string RespondentNameColumn = "RespondentName";
        private const string TelephoneNumberColumn = "TelephoneNumber";
        private const string ITSNameColumn = "ITSName";
        private const string TimeToCallColumn = "TimeToCall";
        private const string TimezoneIDColumn = "TimezoneID";

        private static readonly List<string> PredefinedColumns = [InterviewIdColumn];

        private static readonly List<string> SystemColumns =
        [
            InterviewIdColumn, RespondentNameColumn, TelephoneNumberColumn, 
            ITSNameColumn, TimeToCallColumn, TimezoneIDColumn
        ];

        private readonly ITimezoneService _timezoneService;
        private readonly ISearchableFieldsQueries _searchableFieldsQueries;
        private readonly IReplicationColumnQueries _replicationColumnQueries;
        private readonly InterviewingSettingsProvider _interviewingSettingsProvider;
        private readonly ISurveyQueries _surveyQueries;
        private readonly IInterviewQueries _interviewQueries;

        public InterviewListService(ITimezoneService timezoneService,
            ISearchableFieldsQueries searchableFieldsQueries,
            IReplicationColumnQueries replicationColumnQueries,
            InterviewingSettingsProvider interviewingSettingsProvider,
            ISurveyQueries surveyQueries,
            IInterviewQueries interviewQueries)
        {
            _timezoneService = timezoneService;
            _searchableFieldsQueries = searchableFieldsQueries;
            _replicationColumnQueries = replicationColumnQueries;
            _interviewingSettingsProvider = interviewingSettingsProvider;
            _surveyQueries = surveyQueries;
            _interviewQueries = interviewQueries;
        }

        public async Task<InterviewList> GetSurveyInterviews(int companyId, string projectId, int personId, 
            AssignmentListMode personAssignmentMode, DialType dialType, Dictionary<string, string> parameters)
        {
            var interviewList = new InterviewList() {
                Columns = new List<string>(),
                InterviewsData = new List<Dictionary<string, object>>()
            };

            if (!AreParametersValid(parameters))
            {
                return interviewList;
            }

            var survey = await _surveyQueries.GetAsync(companyId, projectId);
            var searchableColumns = await GetSearchableColumns(companyId, survey.Id);
            var searchableColumnNames = searchableColumns.Select(x => x.ColumnName).ToList();
            
            string filterQuery = null;
            DynamicParameters filterParams = null;
            if (parameters != null && parameters.Any())
            {
                (filterQuery, filterParams) = await GetFilterQuery(companyId, survey.Id, parameters, searchableColumns);
            }

            var interviewsCountShownInManualMode = _interviewingSettingsProvider.GetInterviewsCountShownInManualMode(companyId);
            var useRandomization = _interviewingSettingsProvider.GetEnableInterviewsRandomization(companyId);
            var orderByPriority = _interviewingSettingsProvider.GetOrderInterviewsByPriority(companyId);
            var randomizationPoolSize = _interviewingSettingsProvider.GetRandomizationInterviewCount(companyId);
            var manualCallsInsideShiftOnly = _interviewingSettingsProvider.GetManualCallsInsideShiftOnly(companyId);
            
            var interviews = await _interviewQueries.GetSurveyInterviews(companyId, survey.Id, personId,
                personAssignmentMode, (int)dialType, searchableColumnNames, filterQuery, filterParams, interviewsCountShownInManualMode, 
                orderByPriority, useRandomization, randomizationPoolSize, manualCallsInsideShiftOnly);

            var enabledSearchableFields = (await _searchableFieldsQueries.GetEnabledFieldsToFilterDataTable(companyId, survey.Id)).ToList();
            interviews = ReorderColumns(interviews, enabledSearchableFields);
            
            var surveyInterviewsTable = await GetSurveyInterviewsTable(companyId, interviews);

            if (surveyInterviewsTable == null)
            {
                return interviewList;
            }

            foreach (DataRow row in surveyInterviewsTable.Rows)
            {
                var surveyInterview = Enumerable.Range(0, surveyInterviewsTable.Columns.Count)
                    .ToDictionary(i => surveyInterviewsTable.Columns[i].ColumnName,
                        i => row.ItemArray[i]);

                interviewList.InterviewsData.Add(surveyInterview);
            }

            foreach (DataColumn dataColumn in surveyInterviewsTable.Columns)
            {
                interviewList.Columns.Add(dataColumn.ColumnName);
            }

            return interviewList;
        }

        private DataTable ReorderColumns(DataTable interviews, List<string> enabledSearchableFields)
        {
            DataTable reorderedTable = new DataTable();
            reorderedTable.Columns.Add(InterviewIdColumn, interviews.Columns[InterviewIdColumn].DataType);
            reorderedTable.Columns.Add(TimezoneIDColumn, interviews.Columns[TimezoneIDColumn].DataType);

            var fields = enabledSearchableFields.Where(x => interviews.Columns.Contains(x)).ToList();
            foreach (var field in fields)
            {
                reorderedTable.Columns.Add(field, interviews.Columns[field].DataType);
            }

            foreach (DataRow row in interviews.Rows)
            {
                DataRow newRow = reorderedTable.NewRow();
                newRow[InterviewIdColumn] = row[InterviewIdColumn];
                newRow[TimezoneIDColumn] = row[TimezoneIDColumn];
                
                foreach (var field in fields)
                {
                    newRow[field] = row[field];
                }

                reorderedTable.Rows.Add(newRow);
            }

            return reorderedTable;
        }

        private bool AreParametersValid(Dictionary<string, string> parameters)
        {
            var interviewId = parameters.FirstOrDefault(p => p.Key == InterviewIdColumn);

            return string.IsNullOrEmpty(interviewId.Value) || int.TryParse(interviewId.Value, out _);
        }

        private async Task<DataTable> GetSurveyInterviewsTable(int companyId, DataTable interviewsTable)
        {
            if (interviewsTable.Columns.Count == 0) return null;
            
            interviewsTable = await AdjustDateTimeColumns(companyId, interviewsTable);
            interviewsTable = ExcludeDuplicatesForPredefinedColumns(interviewsTable);

            foreach (DataColumn c in interviewsTable.Columns)
            {
                if (IsStartedWithAlias(c.ColumnName))
                {
                    c.ColumnName = ExtractColumnNameFromNameWithAlias(c.ColumnName);
                }
            }

            return interviewsTable;
        }

        private static bool IsStartedWithAlias(string columnName)
        {
            return columnName.StartsWith(Constants.VariableAliasPrefix);
        }

        private static string ExtractColumnNameFromNameWithAlias(string columnNameWithAlias)
        {
            return Regex.Replace(columnNameWithAlias, "^" + Constants.VariableAliasPrefix, string.Empty);
        }

        private async Task<(string, DynamicParameters)> GetFilterQuery(int companyId, int surveyId, Dictionary<string, string> parameters, List<ReplicationColumn> availableColumns)
        {
            var availableColumnNames = availableColumns.Select(x => x.ColumnName).ToList();
            var systemColumnsForFiltering = await _searchableFieldsQueries.GetEnabledSystemFields(companyId, surveyId);
            availableColumnNames.AddRange(systemColumnsForFiltering);
            
            var validParameters = parameters.Where(x => 
                CheckPredefinedColumnName(x.Key) ||
                availableColumnNames.Contains(x.Key)).ToDictionary(p => p.Key, p => p.Value);

            var replicationParameters = validParameters.Where(p => !SystemColumns.Contains(p.Key)).ToList();
            foreach (var parameter in replicationParameters)
            {
                validParameters.Add(Constants.VariableAliasPrefix + parameter.Key, parameter.Value);
                validParameters.Remove(parameter.Key);
            }

            return CreateFilterQuery(validParameters, availableColumns, systemColumnsForFiltering);
        }
        
        private async Task<DataTable> AdjustDateTimeColumns(int companyId, DataTable interviewsDataTable)
        {
            if (!interviewsDataTable.Columns.Contains("TimeToCall"))
            {
                interviewsDataTable.Columns.Remove("TimezoneID");
                return interviewsDataTable;
            }

            interviewsDataTable.Columns.Add("RespondentTime", typeof(string));
            int? defaultCallCenterTimezoneId = null;
            foreach (DataRow row in interviewsDataTable.Rows)
            {
                var interviewTimezoneId = ConvertToInt(row["TimezoneID"]);
                if (interviewTimezoneId.GetValueOrDefault() == 0)
                {
                    defaultCallCenterTimezoneId ??= await _timezoneService.GetDefaultCallCenterTimezoneId(companyId);
                    interviewTimezoneId = defaultCallCenterTimezoneId;
                }
                var timeToCall = (DateTime)row["TimeToCall"];
                DateTime timeInInterviewTimezone;
                try
                {
                    timeInInterviewTimezone = await _timezoneService.ConvertTimeFromUtc(companyId, interviewTimezoneId.GetValueOrDefault(), timeToCall);
                }
                catch (ArgumentException)
                {
                    defaultCallCenterTimezoneId ??= await _timezoneService.GetDefaultCallCenterTimezoneId(companyId);
                    timeInInterviewTimezone =
                        await _timezoneService.ConvertTimeFromUtc(companyId, (int)defaultCallCenterTimezoneId,
                            timeToCall);
                }
                row["RespondentTime"] = timeInInterviewTimezone.ToString("s");
            }

            interviewsDataTable.Columns.Remove("TimezoneID");
            return interviewsDataTable;
        }

        private static int? ConvertToInt(object cellValue)
        {
            int? timezoneId = null;
            if (cellValue != DBNull.Value)
            {
                timezoneId = (int)cellValue;
            }

            return timezoneId;
        }

        private static bool CheckPredefinedColumnName(string columnName)
        {
            return PredefinedColumns.Contains(columnName);
        }

        private async Task<List<ReplicationColumn>> GetSearchableColumns(int companyId, int surveyId)
        {
            var searchableFields = (await _searchableFieldsQueries.GetEnabledVariableFields(companyId, surveyId)).ToList();
            var replicatedColumns = await _replicationColumnQueries.GetBySurveyId(companyId, surveyId);
            return replicatedColumns.Where(x => searchableFields.Exists(y => y == x.ColumnName)).ToList();
        }
        
        private (string, DynamicParameters) CreateFilterQuery(
            Dictionary<string, string> parameters, 
            IEnumerable<ReplicationColumn> availableColumns, 
            IEnumerable<string> systemColumnsForFiltering)
        {
            var replicationColumns = availableColumns as ReplicationColumn[] ?? availableColumns.ToArray();
            var columnsWithStringType = GetColumnsWithStringType(replicationColumns, systemColumnsForFiltering);
            var columnsWithIntegerType = GetColumnsWithIntegerType(replicationColumns);

            var conditions = new List<string>();
            var dynamicParams = new DynamicParameters();
            int paramIndex = 0;
            foreach (var p in parameters)
            {
                var value = p.Value;

                if (string.IsNullOrEmpty(value)) continue;

                value = value.Trim();

                //Return always "false" statement when the type of parameter is not coincides with value.
                //We need it to return empty interviews list and fill columns data for client.
                if (columnsWithIntegerType.Contains(p.Key))
                {
                    if (!long.TryParse(p.Value, out _))
                    {
                        return ("1 = 2", new DynamicParameters());
                    }
                }

                var paramName = $"@Param{paramIndex++}";
                if (columnsWithStringType.Contains(p.Key))
                {
                    conditions.Add($"{p.Key} LIKE {paramName}");
                    dynamicParams.Add(paramName, "%" + value + "%");
                }
                else
                {
                    conditions.Add($"{p.Key} = {paramName}");
                    dynamicParams.Add(paramName, value);
                }
            }

            return (string.Join(" AND ", conditions.ToArray()), dynamicParams);
        }
        
        private List<string> GetColumnsWithStringType(IEnumerable<ReplicationColumn> availableColumns, IEnumerable<string> systemColumnsForFiltering)
        {
            var stringSqlDataTypesId = new List<int> {
                (int)SqlDataType.NVarChar,
                (int)SqlDataType.Char,
                (int)SqlDataType.VarChar,
                (int)SqlDataType.NChar,
                (int)SqlDataType.NVarCharMax,
                (int)SqlDataType.VarCharMax
            };

            var result = availableColumns.Where(x => stringSqlDataTypesId.Contains(x.ColumnType)).Select(x => Constants.VariableAliasPrefix + x.ColumnName).ToList();
            result.AddRange(systemColumnsForFiltering);
            
            return result;
        }

        private static List<string> GetColumnsWithIntegerType(IEnumerable<ReplicationColumn> availableColumns)
        {
            var numericalDataTypes = new List<int> {
                (int)SqlDataType.BigInt,
                (int)SqlDataType.Int,
                (int)SqlDataType.SmallInt,
                (int)SqlDataType.TinyInt,
                (int)SqlDataType.Bit
            };

            return availableColumns.Where(x => numericalDataTypes.Contains(x.ColumnType)).Select(x => Constants.VariableAliasPrefix + x.ColumnName).ToList();
        }

        private static DataTable ExcludeDuplicatesForPredefinedColumns(DataTable interviewsDataTable)
        {
            foreach (var columnName in PredefinedColumns)
            {
                var columnNameWithPrefix = Constants.VariableAliasPrefix + columnName;
                if (interviewsDataTable.Columns.Contains(columnNameWithPrefix))
                {
                    interviewsDataTable.Columns.Remove(columnNameWithPrefix);
                }
            }

            return interviewsDataTable;
        }
    }
}