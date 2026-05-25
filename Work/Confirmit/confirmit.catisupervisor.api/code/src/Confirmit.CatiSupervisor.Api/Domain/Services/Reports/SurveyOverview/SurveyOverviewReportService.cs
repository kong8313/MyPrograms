using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Linq;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports.SurveyOverview;

public class SurveyOverviewReportService : ReportBase
{
    private readonly ToggleSettingsProvider _settingsProvider;
    private readonly SurveyOverviewReportDataProvider _surveyOverviewReportDataProvider;

    public SurveyOverviewReportService(
        ToggleSettingsProvider settingsProvider,
        IServiceProvider serviceProvider,
        SurveyOverviewReportDataProvider surveyOverviewReportDataProvider)
        : base(serviceProvider)
    {
        _settingsProvider = settingsProvider;
        _surveyOverviewReportDataProvider = surveyOverviewReportDataProvider;
    }

    public async Task<SurveyOverviewReport> GetReport(int companyId, SurveyOverviewReportParameters parameters)
    {
        var surveyIds = await GetSurveyIds(parameters.SurveyIds);
        var bvParameters = new BvSpSurveyOverviewReportParameters() {
            SurveySids = StringService.Join(surveyIds),
            PersonSids = StringService.Join(await GetPersonsListParameters(parameters.GroupIds, parameters.InterviewerIds)),
            CompletedItses = StringService.Join(parameters.StatusCodes) ?? "13",
            UseDialer = parameters.ShowDialerAttempts,
            HideEmpty = !parameters.IncludeZeroValues,
            StartDateTime = await ConvertTimeToUtc(companyId, parameters.StartTime) ?? SqlDateTime.MinValue.Value,
            EndDateTime = await ConvertTimeToUtc(companyId, parameters.EndTime) ?? SqlDateTime.MaxValue.Value,
            StartShift = await ConvertTimeToUtc(companyId, parameters.ShiftStartTime),
            EndShift = await ConvertTimeToUtc(companyId, parameters.ShiftEndTime),
            SurveyDataFilter = await GetSurveyVariablesFilterString(surveyIds, parameters.SurveyVariables),
            CallCenterIds = StringService.Join(await GetCallCenterIds(parameters.CallCenterIds, parameters.ShowDialerAttempts)),
            IncludeOpenEndReviewTimeInInterviewDuration = _settingsProvider.IncludeOpenEndReviewTimeInInterviewDuration
        };

        var data = await _surveyOverviewReportDataProvider.GetReportData(companyId, bvParameters);
        return ProcessReportData(data);
    }

    private SurveyOverviewReport ProcessReportData(IEnumerable<BvSpSurveyOverviewReportEntity> data)
    {
        var items = data.Select(GetReportItem).ToList();
        var report = new SurveyOverviewReport() {
            Items = items,
            TotalCount = items.Count()
        };

        var completedInterviewsDurationTotal = 0.0;
        var logonTimeWithoutBreaks = 0.0;
        foreach (var item in items)
        {
            report.CompletesCountTotal += item.CompletesCount;
            report.InterviewsCountTotal += item.InterviewsCount;
            report.WaitingTimeHoursTotal += item.WaitingTimeHours;
            report.LogOnTimeHoursTotal += item.LogOnTimeHours;
            logonTimeWithoutBreaks += item.LogOnHoursWithoutBreaks;
            completedInterviewsDurationTotal += item.AvgCompletedInterviewsDurationMin * item.CompletesCount;
        }

        if (report.CompletesCountTotal > 0)
        {
            report.AvgCompletedInterviewsDurationMinTotal = completedInterviewsDurationTotal / report.CompletesCountTotal;
            report.InterviewsPerCompletesTotal = (double)report.InterviewsCountTotal / report.CompletesCountTotal;
        }

        if (logonTimeWithoutBreaks > 0)
        {
            report.CompletesPerHourTotal = report.CompletesCountTotal / logonTimeWithoutBreaks;
            report.InterviewsPerHourTotal = report.InterviewsCountTotal / logonTimeWithoutBreaks;
        }

        return report;
    }

    private SurveyOverviewReportItem GetReportItem(BvSpSurveyOverviewReportEntity data)
    {
        var logOnHoursWithoutBreaks = (data.LogOnTime - data.OnBreakTimePaid - data.OnBreakTimeUnpaid) / 3600.0;
        return new SurveyOverviewReportItem() {
            Id = data.SurveyId,
            ProjectId = data.ProjectId,
            Name = data.Title,
            InterviewsCount = data.DialingsCount,
            CompletesCount = data.Completes,
            WaitingTimeHours = data.WaitingTime / 3600.0,
            LogOnTimeHours = data.LogOnTime / 3600.0,
            InterviewsPerCompletes = data.Completes != 0 ? (double)data.DialingsCount / data.Completes : 0,
            AvgCompletedInterviewsDurationMin = data.AverageCompletedInterviewDuration / 60.0,
            LogOnHoursWithoutBreaks = logOnHoursWithoutBreaks > 0 ? logOnHoursWithoutBreaks : 0,
            CompletesPerHour = logOnHoursWithoutBreaks > 0 ? data.Completes / logOnHoursWithoutBreaks : 0,
            InterviewsPerHour = logOnHoursWithoutBreaks > 0 ? data.DialingsCount / logOnHoursWithoutBreaks : 0
        };
    }
}