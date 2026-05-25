using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Common.Constants;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Common.Utilities;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database.Surveys;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey.CallManagement;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.OldQueriesImplementation;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement.SqlFilterImplementation;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Microsoft.AspNetCore.OData.Query;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Surveys.CallManagement;

public class CallManagementInterviewsService
{
    private readonly SurveyService _surveyService;
    private readonly InterviewsQueries _interviewQueries;
    private readonly ITimezoneService _timezoneService;
    private readonly IUserInfoProvider _userInfoProvider;
    private readonly SqlFilterService _sqlFilterService;
    private readonly OldFilterService _oldFilterService;
    private readonly ICallCentersProvider _callCentersProvider;
    private readonly SearchableFieldsService _searchableFieldsService;

    public CallManagementInterviewsService(
        InterviewsQueries interviewQueries,
        ITimezoneService timezoneService,
        IUserInfoProvider userInfoProvider,
        SqlFilterService sqlFilterService,
        OldFilterService oldFilterService,
        ICallCentersProvider callCentersProvider,
        SearchableFieldsService searchableFieldsService, SurveyService surveyService)
    {
        _interviewQueries = interviewQueries;
        _timezoneService = timezoneService;
        _userInfoProvider = userInfoProvider;
        _sqlFilterService = sqlFilterService;
        _oldFilterService = oldFilterService;
        _callCentersProvider = callCentersProvider;
        _searchableFieldsService = searchableFieldsService;
        _surveyService = surveyService;
    }

    public async Task<CallManagementInterview> GetCallManagementInterview(int companyId, string projectId, int interviewId)
    {
        var survey = await _surveyService.TryGetSurvey(companyId, projectId);
        var conditions = new List<SqlCondition>()
        {
            new("Id", TableTypes.Interview, FilterOperator.Equal, interviewId.ToString(), VariableTypes.Integer, true)
        };

        var rangingArgs = ODataPagingConverter.ConvertODataToRangingArgs(null);
        var resourceCollection = await GetInterviews(survey.Sid, survey.StateGroupId, QueryType.All, conditions, null, [], rangingArgs);

        var interview = resourceCollection.Items.SingleOrDefault();
        await ConvertTimeByTimezone(companyId, [interview], InterviewsTimezoneSettings.Respondent);

        var timezoneId = interview.TimezoneId ?? await _timezoneService.GetDefaultCallCenterTimezoneId(companyId);
        var currentTime = await ConvertTime(companyId, timezoneId, DateTimeOffset.UtcNow);

        return new CallManagementInterview
        {
            Interview = interview,
            CurrentTimeInRespondentTimezone = currentTime.Value
        };
    }

    public async Task<ResourceCollection<CallManagementInterviewsListItem>> GetCallManagementInterviews(int companyId, string projectId,
        QueryType mode,
        ODataQueryOptions options, int? filterId, InterviewsTimezoneSettings timezoneSettings)
    {
        var survey = await _surveyService.TryGetSurvey(companyId, projectId);

        var selectedSearchableFields = await _searchableFieldsService.GetSelectedSearchableFields(survey);

        var rangingArgs = ODataPagingConverter.ConvertODataToRangingArgs(options);

        var conditions = ODataFilterConverter.ConvertODataFilterToSqlConditions(options, selectedSearchableFields);

        var data = await GetInterviews(survey.Sid, survey.StateGroupId, mode, conditions, filterId,
            selectedSearchableFields.Select(x => x.Name).ToArray(), rangingArgs);

        await ConvertTimeByTimezone(companyId, data.Items, timezoneSettings);

        return data;
    }

    private async Task<ResourceCollection<CallManagementInterviewsListItem>> GetInterviews(int surveyId, int stateGroupId, QueryType mode,
        List<SqlCondition> conditions, int? filterId, string[] selectConfirmitVariables,
        RangingArgs rangingArgs)
    {
        if ((mode == QueryType.All || mode == QueryType.Suspended) && rangingArgs.Sorting.PropertyName == "CallID")
        {
            rangingArgs.Sorting = new SortingArgs("InterviewID", rangingArgs.Sorting.IsAscending);
        }

        if (filterId.HasValue && filterId.Value == 0)
        {
            throw new ArgumentException(
                String.Format("{0} identifier {1} is not valid.", "Filter", filterId.Value),
                "filterId"
            );
        }

        var filter = await _sqlFilterService.GetExtendedFilter(filterId, surveyId, conditions);

        if (filter == null && filterId != null && filterId != 0)
            throw new UserMessageException($"Filter with Id {filterId.Value} does not exist", FailedRequestReasons.FilterNotFound);

        string selectInterviewsQuery = GenerateSelectInterviewQuery(
            surveyId,
            stateGroupId,
            filter,
            GetModeForSelect(mode),
            selectConfirmitVariables,
            rangingArgs,
            out string counterQuery);

        var res = _interviewQueries.GetCallsRange(_userInfoProvider.CompanyId, selectInterviewsQuery, counterQuery, out var total);

        var data = InterviewDataConverter.ConvertDataTableToInterviews(res);

        if (!_userInfoProvider.HasAccessToPiiData)
        {
            await HidePiiData(data);
        }

        var result = new ResourceCollection<CallManagementInterviewsListItem>()
        {
            TotalCount = total,
            ItemCount = data.Count,
            Items = data
        };

        return result;
    }

    private async Task ConvertTimeByTimezone(int companyId, IEnumerable<InterviewsListItem> interviewList,
        InterviewsTimezoneSettings timezoneSettings)
    {
        if (timezoneSettings == InterviewsTimezoneSettings.UTC)
            return;

        var localTimezoneId = await _timezoneService.GetDefaultCallCenterTimezoneId(companyId);

        foreach (var item in interviewList)
        {
            var timezoneId = timezoneSettings == InterviewsTimezoneSettings.Local
                ? localTimezoneId
                : item.TimezoneId ?? localTimezoneId;

            item.TimeToCall = await ConvertTime(companyId, timezoneId, item.TimeToCall);
            item.TimeOfLastCall = await ConvertTime(companyId, timezoneId, item.TimeOfLastCall);
            item.AppointmentTime = await ConvertTime(companyId, timezoneId, item.AppointmentTime);
            item.AppointmentExpiration = await ConvertTime(companyId, timezoneId, item.AppointmentExpiration);
            item.ExpireTime = await ConvertTime(companyId, timezoneId, item.ExpireTime);
        }
    }

    private async Task<DateTimeOffset?> ConvertTime(int companyId, int timezoneId, DateTimeOffset? utcTime)
    {
        if (utcTime == null)
            return null;

        var timezoneInfo = await _timezoneService.GetTimezoneInfo(companyId, timezoneId);

        return TimeZoneInfo.ConvertTime(utcTime.Value, timezoneInfo);
    }

    private async Task HidePiiData(List<CallManagementInterviewsListItem> list)
    {
        var hidePii = await _callCentersProvider.HidePii();

        if (!hidePii)
        {
            return;
        }

        foreach (var row in list)
        {
            row.TelephoneNumber = "***";
            row.RespondentName = "***";
        }
    }

    private string GenerateSelectInterviewQuery(
        int surveyId,
        int stateGroupId,
        SqlFilter filter,
        FilterGenerateMode mode,
        string[] selectConfirmitVariables,
        RangingArgs rangingArgs,
        out string counterQuery)
    {
        var replicatedColumns = selectConfirmitVariables.Select(x =>
            new ReplicatedColumn(x, CallManagement.OldQueriesImplementation.ConfirmitVariablesHelper.GetConfirmitVariableAlias(x))).ToArray();

        var query = _oldFilterService.GenerateSqlWithSelect(
            filter,
            surveyId,
            stateGroupId,
            mode,
            rangingArgs,
            replicatedColumns,
            out counterQuery);

        return query;
    }

    private static FilterGenerateMode GetModeForSelect(QueryType queryType)
    {
        switch (queryType)
        {
            case QueryType.Scheduled:
                return FilterGenerateMode.ScheduledInterviews;
            case QueryType.Suspended:
                return FilterGenerateMode.SuspendedInterviews;
            case QueryType.All:
                return FilterGenerateMode.AllInterviews;
            case QueryType.HighPriorityCalls:
                return FilterGenerateMode.HighPriorityInterviews;
            case QueryType.SentToDialer:
                return FilterGenerateMode.SentToDialerInterviews;
            case QueryType.AvailableNow:
                return FilterGenerateMode.CallsAvailableNow;
            default:
                throw new ArgumentException(
                    String.Format("Query type '{0}' is not valid for this action.", queryType),
                    "callState"
                );
        }
    }
}