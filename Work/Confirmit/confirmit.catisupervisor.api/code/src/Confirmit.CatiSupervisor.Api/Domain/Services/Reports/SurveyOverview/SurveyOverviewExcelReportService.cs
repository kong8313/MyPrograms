using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Infrastructure;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports.SurveyOverview;

public class SurveyOverviewExcelReportService : ExcelReportBaseService<SurveyOverviewExcelReportParameters, SurveyOverviewReport>
{
    public SurveyOverviewExcelReportService(IServiceProvider services) : base(services)
    {
    }

    protected override string TemplateFileName => "SurveyOverviewReportTemplate.xlsx";

    protected override int GetTemplateRowIndex(ExcelTemplateFile excelFile)
    {
        var cellName = GetTemplateCellName(nameof(SurveyOverviewReportItem.Name));
        var rowIndex = excelFile.GetRowIndexOfTemplateCell(cellName).Value;

        return rowIndex;
    }

    protected override void AdjustSheet(ExcelTemplateFile excelFile, SurveyOverviewExcelReportParameters parameters, SurveyOverviewReport report)
    {

        var logonTimeHeader = "Log On Time";
        var waitingTimeHeader = "Waiting Time";
        var avgCompleteLength = "Avg. complete length";
        if (parameters.TimeRepresentationType == TimeRepresentationType.Decimal)
        {
            logonTimeHeader += " (hours)";
            waitingTimeHeader += " (hours)";
            avgCompleteLength += " (min)";
        }

        var cellName = GetTemplateCellName("LogOnTimeHeader");
        var cellData = GetCellData(cellName, logonTimeHeader);
        excelFile.SetTemplateValue(cellData);

        cellName = GetTemplateCellName("WaitingTimeHeader");
        cellData = GetCellData(cellName, waitingTimeHeader);
        excelFile.SetTemplateValue(cellData);
        
        cellName = GetTemplateCellName("AvgCompleteLength");
        cellData = GetCellData(cellName, avgCompleteLength);
        excelFile.SetTemplateValue(cellData);
    }


    protected override async Task<ExcelReportData> GetExcelReportData(int companyId, SurveyOverviewExcelReportParameters parameters, SurveyOverviewReport report, CancellationToken cancellationToken)
    {
        var currentLocalDateTime = await GetCurrentLocalDateTime(companyId);
        var values = new SurveyOverviewExcelReportData() {
            CurrentDateTime = currentLocalDateTime,
            DateRange = GetDateRange(parameters.StartTime, parameters.EndTime ?? currentLocalDateTime),
            ShiftRange = GetShiftRange(parameters.ShiftStartTime, parameters.ShiftEndTime),
            TotalCount = report.TotalCount,
            InterviewerNames = await GetInterviewerNames(parameters.InterviewerIds),
            CallCenters = await GetCallCenterNames(parameters.CallCenterIds),
            GroupNames = await GetGroupNames(parameters.GroupIds),
            SurveyVariables = await GetSurveyVariables(parameters.SurveyIds, parameters.SurveyVariables, cancellationToken),
            CompletesCountTotal = report.CompletesCountTotal,
            InterviewsCountTotal = report.InterviewsCountTotal,
            CompletesPerHourTotal = report.CompletesPerHourTotal,
            InterviewsPerCompletesTotal = report.InterviewsPerCompletesTotal,
            InterviewsPerHourTotal = report.InterviewsPerHourTotal,
            WaitingTimeHoursTotal = GetHoursString(report.WaitingTimeHoursTotal, parameters.TimeRepresentationType),
            LogOnTimeHoursTotal = GetHoursString(report.LogOnTimeHoursTotal, parameters.TimeRepresentationType),
            AvgCompletedInterviewsDurationMinTotal = GetMinutesString(report.AvgCompletedInterviewsDurationMinTotal, parameters.TimeRepresentationType)
        };

        var data = new ExcelReportData() {
            Items = report.Items.Select(x => GetItemCellData(x, parameters.TimeRepresentationType)),
            Values = GetTemplateCells(values)
        };

        return data;
    }

    private IEnumerable<CellData> GetItemCellData(SurveyOverviewReportItem item, TimeRepresentationType timeRepresentationType)
    {
        return GetTemplateCells(new {
            item.Id,
            item.Name,
            item.ProjectId,
            item.CompletesCount,
            item.InterviewsCount,
            item.CompletesPerHour,
            item.InterviewsPerHour,
            item.InterviewsPerCompletes,
            WaitingTimeHours = GetHoursString(item.WaitingTimeHours, timeRepresentationType),
            LogOnTimeHours = GetHoursString(item.LogOnTimeHours, timeRepresentationType),
            AvgCompletedInterviewsDurationMin = GetMinutesString(item.AvgCompletedInterviewsDurationMin, timeRepresentationType)
        });
    }

    private string GetHoursString(double hours, TimeRepresentationType timeRepresentationType)
    {
        return _timeRepresentationService.GetHoursString(Convert.ToInt32(hours * 3600), timeRepresentationType);
    }

    private string GetMinutesString(double minutes, TimeRepresentationType timeRepresentationType)
    {
        return _timeRepresentationService.GetMinutesString(Convert.ToInt32(minutes * 60), timeRepresentationType);
    }
}