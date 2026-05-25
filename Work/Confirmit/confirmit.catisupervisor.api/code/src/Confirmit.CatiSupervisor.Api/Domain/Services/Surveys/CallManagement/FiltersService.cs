using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement;

public class FiltersService
{
    private readonly FiltersQueries _filtersQueries;
    private readonly FilterFieldsQueries _filterFieldsQueries;
    private readonly SurveysQueries _surveysQueries;
    private readonly ReplicationColumnsQueries _replicationColumnsQueries;

    public FiltersService(
        FiltersQueries filtersQueries,
        FilterFieldsQueries filterFieldsQueries,
        SurveysQueries surveysQueries,
        ReplicationColumnsQueries replicationColumnsQueries)
    {
        _filtersQueries = filtersQueries;
        _filterFieldsQueries = filterFieldsQueries;
        _surveysQueries = surveysQueries;
        _replicationColumnsQueries = replicationColumnsQueries;
    }

    public async Task<List<FiltersListItem>> GetFilters(
        int companyId, string projectId, bool includeSiteWide, QueryType? mode = null)
    {
        var survey = await _surveysQueries.GetSurveyByProjectId(companyId, projectId);
        if (survey == null)
            throw new ApiException(HttpStatusCode.NotFound, $"Survey with Id {projectId} not found");

        var filters = await _filtersQueries.GetFilters(companyId, survey.Sid, includeSiteWide);

        if (mode == null)
        {
            return filters.Select(x => new FiltersListItem
            {
                Id = x.Sid,
                Name = x.Name,
                IsApplicable = true
            }).ToList();
        }

        var replicatedColumns = await _replicationColumnsQueries.GetBySurveyId(survey.Sid);
        var replicatedColumnNames = new HashSet<string>(
            replicatedColumns.Select(x => x.ColumnName), StringComparer.OrdinalIgnoreCase);

        var unsupportedTableTypes = GetUnsupportedTableTypes(mode.Value);

        var filterIds = filters.Select(f => f.Sid).ToList();
        var allFilterFields = await _filterFieldsQueries.GetFilterFieldsByFilterIds(filterIds);
        var fieldsByFilter = allFilterFields
            .GroupBy(f => f.FilterSid)
            .ToDictionary(g => g.Key, g => g.ToList());

        var result = new List<FiltersListItem>();

        foreach (var filter in filters)
        {
            var (notApplicableFields, reason) = await CollectNotApplicableFields(
                filter.Sid,
                fieldsByFilter,
                unsupportedTableTypes,
                replicatedColumnNames,
                new HashSet<int>());

            result.Add(new FiltersListItem
            {
                Id = filter.Sid,
                Name = filter.Name,
                IsApplicable = notApplicableFields.Count == 0,
                IncompatibilityReason = reason?.ToString(),
                NotApplicableFields = notApplicableFields.Count > 0 ? notApplicableFields : null
            });
        }

        return result;
    }

    /// <summary>
    /// Validates all fields of a filter (including subfilters recursively) and collects names of
    /// fields that are not applicable in the current view context.
    ///
    /// A field is considered not applicable if:
    /// 1. Its table type (Call, ShiftType, Resource, Appointment) is not supported by the current
    ///    call management view mode (e.g. Priority which is a Call field is not available in the
    ///    Suspended view).
    /// 2. It references a survey question (CFVariables) whose column no longer exists in the
    ///    survey's replicated columns (i.e. the question was removed or is not enabled as a CATI filter).
    ///
    /// For subfilter references (FilterOperator.Subfilter), the method recursively follows the
    /// reference and validates the subfilter's fields as well. A visited set prevents infinite
    /// loops from circular subfilter references.
    /// </summary>
    private async Task<(List<string> NotApplicableFields, AdvancedFilterIncompatibilityReasons? Reason)> CollectNotApplicableFields(
        int filterId,
        Dictionary<int, List<BvFilterFields>> fieldsByFilter,
        HashSet<TableTypes> unsupportedTableTypes,
        HashSet<string> replicatedColumnNames,
        HashSet<int> visitedFilters)
    {
        var notApplicableFields = new List<string>();
        AdvancedFilterIncompatibilityReasons? reason = null;

        if (!visitedFilters.Add(filterId))
            return (notApplicableFields, reason);

        if (!fieldsByFilter.TryGetValue(filterId, out var fields))
        {
            fields = await _filterFieldsQueries.GetFilterFields(filterId);
            fieldsByFilter[filterId] = fields;
        }

        foreach (var field in fields)
        {
            // Subfilter references point to another filter by ID; validate recursively
            if ((FilterOperator)field.Sign == FilterOperator.Subfilter)
            {
                if (int.TryParse(field.Value, out var subFilterId))
                {
                    var (subFields, subReason) = await CollectNotApplicableFields(
                        subFilterId, fieldsByFilter, unsupportedTableTypes,
                        replicatedColumnNames, visitedFilters);
                    notApplicableFields.AddRange(subFields);
                    reason ??= subReason;
                }
                continue;
            }

            var tableType = (TableTypes)field.Table;

            // Check if the field's table type is unsupported for the current view mode
            // (e.g. ShiftType/Resource are not joinable in All view; Call/Appointment additionally in Suspended)
            if (unsupportedTableTypes.Any(unsupported => (tableType & unsupported) != 0))
            {
                notApplicableFields.Add(field.Column);
                reason ??= AdvancedFilterIncompatibilityReasons.FieldsNotSupportedByView;
                continue;
            }

            // Check if the field references a survey question that is no longer available
            if ((tableType & TableTypes.CFVariables) == TableTypes.CFVariables
                && !replicatedColumnNames.Contains(field.Column))
            {
                notApplicableFields.Add(field.Column);
                reason ??= AdvancedFilterIncompatibilityReasons.SurveyQuestionsNotAvailable;
            }
        }

        return (notApplicableFields, reason);
    }

    /// <summary>
    /// Returns the set of table types that cannot be joined for a given view mode.
    /// Derived from the original CATI BaseQuery.CreateJoin exception-throwing behavior:
    /// - InterviewIDsQuery (All): AddJoinOnShiftTypeTable and AddJoinOnResourceTable throw
    /// - SuspendedInterviewIDsQuery (Suspended): additionally AddJoinOnCallTable and
    ///   AddJoinOnAppointmentTable throw (suspended interviews have no call record)
    /// - All other views (Scheduled, AvailableNow, etc.) support all table types
    /// </summary>
    private static HashSet<TableTypes> GetUnsupportedTableTypes(QueryType mode)
    {
        return mode switch
        {
            QueryType.Suspended => new HashSet<TableTypes>
            {
                TableTypes.Call,
                TableTypes.ShiftType,
                TableTypes.Resource,
                TableTypes.Appointment
            },
            QueryType.All => new HashSet<TableTypes>
            {
                TableTypes.ShiftType,
                TableTypes.Resource
            },
            _ => new HashSet<TableTypes>()
        };
    }
}
