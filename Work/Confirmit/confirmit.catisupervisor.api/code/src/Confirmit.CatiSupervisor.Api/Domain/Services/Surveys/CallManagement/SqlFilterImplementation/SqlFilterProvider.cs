using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.SqlFilterImplementation
{
    public class SqlFilterProvider
    {
        private const string ShiftTypeNone = "[NONE]";
        private const string ShiftTypeAnyValid = "[ANY VALID]";
        private const string TimeToCallNowRepresentation = "1899-12-30T00:00:00.000";

        private readonly FiltersQueries _filtersQueries;
        private readonly FilterFieldsQueries _filterFieldsQueries;
        private readonly ReplicationColumnsQueries _replicationColumnsQueries;

        public SqlFilterProvider(FiltersQueries filtersQueries, FilterFieldsQueries filterFieldsQueries, ReplicationColumnsQueries replicationColumnsQueries)
        {
            _filtersQueries = filtersQueries;
            _filterFieldsQueries = filterFieldsQueries;
            _replicationColumnsQueries = replicationColumnsQueries;
        }

        public async Task<List<BvFilterFields>> GetFields(int filterId)
        {
            return await _filterFieldsQueries.GetFilterFields(filterId);
        }

        public async Task<SqlFilter> TryToGetFilter(int? filterId, int surveyId)
        {
            if (filterId == null || filterId == 0)
                return null;

            return await GetFilter(filterId.Value, surveyId);
        }
        
        public async Task<int> AddTempFilter(SqlFilter filter, int surveyId)
        {
            var bvFilter = new BvFilters()
            {
                SurveySid = surveyId,
                Hidden = 1,
                Name = Guid.NewGuid().ToString(),
                AndOrOperator = 1,
                Description = ""
            };
            var filterId = await _filtersQueries.Add(bvFilter);
            
            var filterFields = new List<BvFilterFields>();
            foreach (var condition in filter.Conditions)
            {
                filterFields.Add(new BvFilterFields()
                {
                    FilterSid = filterId,
                    Column = condition.Column,
                    Table = (int)condition.TableType,
                    Value = condition.Value,
                    Sign = (int)condition.Operator,
                    Type = (int)condition.VariableType,
                    IsNeedCast = condition.IsNeedCast
                });
            }
            await _filterFieldsQueries.AddFields(filterFields);

            return filterId;
        }

        public async Task<SqlFilter> GetFilter(int filterId, int surveyId)
        {
            var filter = await _filtersQueries.GetById(filterId);
            if (filter == null)
                return null;
            var fields = await GetFields(filterId);

            var result = new SqlFilter((AndOrOperator)filter.AndOrOperator);

            foreach (var field in fields)
            {
                if ((FilterOperator)field.Sign == FilterOperator.Subfilter)
                {
                    int subFilterId;

                    if (!Int32.TryParse(field.Value, out subFilterId))
                    {
                        throw new InvalidCastException(
                            String.Format("Filter {0} has sub filter with incorrect ID = {1}", filterId, field.Value));
                    }

                    SqlFilter subFilter = await GetFilter(subFilterId, surveyId);

                    if (!subFilter.IsEmpty())
                    {
                        result.AddFilter(subFilter);
                    }
                }
                else
                {
                    if ((TableTypes)field.Table == TableTypes.CFVariables &&
                        await CheckReplicatedVariable(surveyId, field.Column) == false)
                    {
                        throw new UserMessageException($"Filter '{filter.Name}' cannot be applied as it either contains a reference to a survey question that does not have the property 'Enable as CATI filter' checked in authoring, or the question has been removed. Either enabled this property and re-launch the survey or remove it from the filter definition.",
                            FailedRequestReasons.FilterContainsInvalidVariable);
                    }

                    BvFilterFields processedField = ProcessField(field);

                    var condition = new SqlCondition(processedField.Column,
                        (TableTypes)processedField.Table,
                        (FilterOperator)processedField.Sign,
                        processedField.Value,
                        (VariableTypes)processedField.Type,
                        field.IsNeedCast);

                    result.AddCondtion(condition);
                }
            }

            return result;
        }

        private async Task<bool> CheckReplicatedVariable(int surveyId, string variableName)
        {
            return (await _replicationColumnsQueries.GetBySurveyId(surveyId)).Any(x => x.ColumnName.Equals(variableName, StringComparison.OrdinalIgnoreCase));
        }

        private BvFilterFields ProcessField(BvFilterFields field)
        {
            BvFilterFields result = new BvFilterFields {
                Id = field.Id,
                FilterSid = field.FilterSid,
                Table = field.Table,
                Column = field.Column,
                Type = field.Type,
                Sign = field.Sign,
                Value = field.Value
            };

            switch ((TableTypes)field.Table)
            {
                case TableTypes.ShiftType:
                {
                    if (IsFieldShiftTypeNone(field))
                    {
                        result.Table = (int)(TableTypes.Call);
                        result.Sign = (int)FilterOperator.Equal;
                        result.Value = ((int)CallShiftType.None).ToString();
                        result.Type = (int)VariableTypes.Integer;
                        result.Column = "ShiftTypeID";
                    }
                    else if (IsFieldShiftTypeAnyValid(field))
                    {
                        result.Table = (int)(TableTypes.Expression | TableTypes.Call);

                        result.Column = String.Format(
                            "( BvCall.ShiftTypeID <= 0 AND BvCall.ShiftTypeID != {0})", (int)CallShiftType.None);
                    }

                    break;
                }
                case TableTypes.Interview:
                {
                    if (field.Column == "AttemptNumber")
                    {
                        result.Table = (int)(TableTypes.Expression | TableTypes.CFVariables);

                        result.Column = String.Format(
                            "(ISNULL(CFInterview.CallAttemptCount,0){0}{1})",
                            SqlCondition.GetOperatorString((FilterOperator)result.Sign),
                            SqlCondition.GetValueString(
                                (FilterOperator)result.Sign,
                                result.Value,
                                (VariableTypes)result.Type));
                    }

                    break;
                }
                case TableTypes.Call:
                {
                    if (field.Column == "TimeInShift")
                    {
                        result.Table = (int)(TableTypes.Expression | TableTypes.Call);

                        result.Column = String.Format(
                            "((BvCall.TimeInShift != '{0}' AND BvCall.TimeInShift{1}{2}) OR " +
                            "(BvCall.TimeInShift = '{0}' AND DATEADD(ms, -DATEPART(ms, dbo.GetUtcNow()), dbo.GetUtcNow()){1}{2}))",
                            TimeToCallNowRepresentation,
                            SqlCondition.GetOperatorString((FilterOperator)result.Sign),
                            SqlCondition.GetValueString(
                                (FilterOperator)result.Sign,
                                result.Value,
                                (VariableTypes)result.Type));
                    }

                    break;
                }
            }

            return result;
        }

        private bool IsFieldShiftTypeAnyValid(BvFilterFields field)
        {
            return (String.Compare(field.Value, ShiftTypeAnyValid, StringComparison.OrdinalIgnoreCase) == 0);
        }

        private bool IsFieldShiftTypeNone(BvFilterFields field)
        {
            return (String.Compare(field.Value, ShiftTypeNone, StringComparison.OrdinalIgnoreCase) == 0);
        }
    }
}