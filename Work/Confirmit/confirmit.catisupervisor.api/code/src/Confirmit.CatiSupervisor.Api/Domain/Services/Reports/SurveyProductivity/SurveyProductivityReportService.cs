using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports.SurveyProductivity;

public class SurveyProductivityReportService : ReportBase
{
    private readonly SurveyProductivityReportDataProvider _surveyProductivityReportDataProvider;
    private readonly SurveyService _surveyService;

    public SurveyProductivityReportService(SurveyService surveyService, IServiceProvider serviceProvider,
        SurveyProductivityReportDataProvider surveyProductivityReportDataProvider)
        : base(serviceProvider)
    {
        _surveyService = surveyService;
        _surveyProductivityReportDataProvider = surveyProductivityReportDataProvider;
    }

    public async Task<IEnumerable<SurveyInfo>> GetActiveSurveys(int companyId, SurveyProductivityActiveSurveysParameters parameters)
    {
        var surveyIds = await GetSurveyIds(parameters.SurveyIds);
        var bvParameters = new BvSpSurveyProductivityReportParameters() {
            SurveySids = StringService.Join(surveyIds),
            PersonSIDs = StringService.Join(await GetPersonsListParameters(parameters.GroupIds, parameters.InterviewerIds)),
            ITS = StringService.Join(parameters.StatusCodes),
            StartDate = await ConvertTimeToUtc(companyId, parameters.StartTime) ?? SqlDateTime.MinValue.Value,
            EndDate = await ConvertTimeToUtc(companyId, parameters.EndTime) ?? SqlDateTime.MaxValue.Value,
            StartShift = await ConvertTimeToUtc(companyId, parameters.ShiftStartTime),
            EndShift = await ConvertTimeToUtc(companyId, parameters.ShiftEndTime),
            CallCenterIds = StringService.Join(await GetCallCenterIds(parameters.CallCenterIds, includeDialerCallCenter: false))
        };

        return await _surveyProductivityReportDataProvider.GetActiveSurveys(companyId, bvParameters);
    }

    public async Task<SurveyProductivityReport> GetReport(int companyId, SurveyProductivityReportParameters parameters)
    {
        var survey = await _surveyService.TryGetSurvey(companyId, parameters.SurveyId);
        var bvParameters = new BvSpSurveyProductivityReportParameters() {
            SurveySids = survey.Sid.ToString(),
            PersonSIDs = StringService.Join(await GetPersonsListParameters(parameters.GroupIds, parameters.InterviewerIds)),
            ITS = StringService.Join(parameters.StatusCodes),
            StartDate = await ConvertTimeToUtc(companyId, parameters.StartTime) ?? SqlDateTime.MinValue.Value,
            EndDate = await ConvertTimeToUtc(companyId, parameters.EndTime) ?? SqlDateTime.MaxValue.Value,
            StartShift = await ConvertTimeToUtc(companyId, parameters.ShiftStartTime),
            EndShift = await ConvertTimeToUtc(companyId, parameters.ShiftEndTime),
            SurveyDataFilter = await GetSurveyVariablesFilterString(new[] { survey.Sid }, parameters.SurveyVariables),
            CallCenterIds = StringService.Join(await GetCallCenterIds(parameters.CallCenterIds, includeDialerCallCenter: false))
        };

        var data = await _surveyProductivityReportDataProvider.GetReportData(companyId, bvParameters);
        return ProcessReportData(data.ToList(), survey);
    }

    private SurveyProductivityReport ProcessReportData(List<BvSpSurveyProductivityReportEntity> data, BvSurvey survey)
    {
        var items = GetReportItems(data);
        var report = new SurveyProductivityReport {
            Items = items,
            TotalCount = items.Count,
            SurveyId = survey.Sid,
            SurveyName = survey.Description,
            ProjectId = survey.Name
        };

        foreach (var item in items)
        {
            foreach (var stateItem in item.StateItems)
            {
                report.TotalInterviewingTime += stateItem.InterviewTime;
                report.TotalInterviewsCount += stateItem.InterviewCount;
                item.InterviewCount += stateItem.InterviewCount;
                item.InterviewTime += stateItem.InterviewTime;
            }

            item.AverageTime = item.InterviewTime / item.InterviewCount;
        }

        if (items.Count > 0)
        {
            report.AvgInterviewingTime = report.TotalInterviewingTime / items.Count;
            report.AvgInterviewsCount = (double)report.TotalInterviewsCount / items.Count;
        }

        return report;
    }

    private List<SurveyProductivityReportItem> GetReportItems(List<BvSpSurveyProductivityReportEntity> data)
    {
        var result = new List<SurveyProductivityReportItem>();
        foreach (var reportEntity in data)
        {
            var item = result.FirstOrDefault(x => x.PersonId == reportEntity.PersonSID);
            if (item == null)
            {
                item = new SurveyProductivityReportItem {
                    PersonId = reportEntity.PersonSID,
                    PersonName = reportEntity.PersonName,
                    PersonCode = reportEntity.PersonCode,
                    TotalInterviewCount = reportEntity.TotalInterviewCount ?? 0,
                    StateItems = new List<SurveyProductivityReportStateItem>()
                };

                result.Add(item);
            }

            var interviewTime = reportEntity.InterviewTime ?? 0;
            var interviewCount = reportEntity.InterviewCount ?? 0;
            var stateItem = new SurveyProductivityReportStateItem {
                StateId = reportEntity.StateID,
                StateName = reportEntity.StateName,
                InterviewCount = interviewCount,
                InterviewTime = interviewTime,
                AverageTime = interviewCount > 0 ? interviewTime / interviewCount : 0
            };

            item.StateItems.Add(stateItem);
        }

        return result;
    }
}