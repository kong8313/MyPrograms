using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.NetCore.Cati.Framework.Services.Timezone;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports;

public class ReportBase
{
    private readonly ITimezoneService _timezoneService;
    private readonly InterviewersQueries _interviewersQueries;
    private readonly SurveyVariablesFilterService _surveyVariablesFilterService;
    private readonly SurveyService _surveyService;
    private readonly ICallCentersProvider _callCentersProvider;

    protected ReportBase(IServiceProvider services)
    {
        _timezoneService = services.GetService<ITimezoneService>();
        _interviewersQueries = services.GetService<InterviewersQueries>();
        _surveyVariablesFilterService = services.GetService<SurveyVariablesFilterService>();
        _surveyService = services.GetService<SurveyService>();
        _callCentersProvider = services.GetService<ICallCentersProvider>();
    }

    protected async Task<DateTime?> ConvertTimeToUtc(int companyId, DateTime? time)
    {
        var timezoneId = await _timezoneService.GetDefaultCallCenterTimezoneId(companyId);
        return time != null ? await _timezoneService.ConvertTimeToUtc(companyId, timezoneId, time.Value) : null;
    }

    protected async Task<IEnumerable<int>> GetPersonsListParameters(int[] groupIds, int[] interviewerIds)
    {
        var ids = new List<int>();

        if (groupIds != null && groupIds.Any())
            ids.AddRange(await _interviewersQueries.GetInterviewerIdsByGroups(groupIds));

        if (interviewerIds != null && interviewerIds.Any())
            ids.AddRange(interviewerIds);

        return ids.Distinct();
    }

    protected async Task<IEnumerable<int>> GetSurveyIds(string[] projectIds)
    {
        var surveys = await _surveyService.GetBaseSurveyDataList(projectIds);

        return surveys.Select(x => x.Id);
    }

    protected async Task<string> GetSurveyVariablesFilterString(IEnumerable<int> surveyIds, IEnumerable<SurveyVariable> surveyVariables)
    {
        if (surveyVariables == null || !surveyVariables.Any())
            return null;

        if (surveyIds == null || surveyIds.Count() != 1)
            throw new ApiException(HttpStatusCode.BadRequest, "survey variables filter is available only for one survey");

        return await _surveyVariablesFilterService.GetSurveyVariablesFilterString(surveyIds.Single(), surveyVariables);
    }

    protected async Task<int[]> GetCallCenterIds(int[] callCenterIds, bool includeDialerCallCenter)
    {
        var allCallCenters = (await _callCentersProvider.GetCallCentersForCurrentUser()).Select(x => x.Id).ToList();
        if (callCenterIds != null && callCenterIds.Any())
        {
            allCallCenters = allCallCenters.Where(x => callCenterIds.Contains(x)).ToList();
        }

        var dialerCallCenterId = 0;
        if (includeDialerCallCenter)
            allCallCenters.Add(dialerCallCenterId);
        
        return allCallCenters.Distinct().ToArray();
    }
}