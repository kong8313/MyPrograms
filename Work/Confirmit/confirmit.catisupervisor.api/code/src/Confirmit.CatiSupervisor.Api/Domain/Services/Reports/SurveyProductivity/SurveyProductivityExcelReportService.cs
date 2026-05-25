using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Infrastructure;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports.SurveyProductivity;

public class SurveyProductivityExcelReportService : ExcelReportBaseService<SurveyProductivityReportExcelParameters, SurveyProductivityReport>
{
    public SurveyProductivityExcelReportService(IServiceProvider services) : base(services)
    {
    }

    protected override string TemplateFileName => "SurveyProductivityReportTemplate.xlsx";

    protected override int GetTemplateRowIndex(ExcelTemplateFile excelFile)
    {
        var cellName = GetTemplateCellName(nameof(SurveyProductivityReportItem.PersonId));
        var rowIndex = excelFile.GetRowIndexOfTemplateCell(cellName).Value;

        return rowIndex;
    }

    protected override string GetSheetName(SurveyProductivityReport report)
    {
        return report.SurveyName;
    }

    protected override async Task<ExcelReportData> GetExcelReportData(int companyId, SurveyProductivityReportExcelParameters parameters, SurveyProductivityReport report, CancellationToken cancellationToken)
    {
        var currentLocalDateTime = await GetCurrentLocalDateTime(companyId);
        var values = new SurveyProductivityExcelReportData() {
            CurrentDateTime = currentLocalDateTime,
            SurveyName = $"{report.SurveyName}({report.ProjectId})",
            DateRange = GetDateRange(parameters.StartTime, parameters.EndTime ?? currentLocalDateTime),
            ShiftRange = GetShiftRange(parameters.ShiftStartTime, parameters.ShiftEndTime),
            InterviewerNames = await GetInterviewerNames(parameters.InterviewerIds),
            GroupNames = await GetGroupNames(parameters.GroupIds),
            SurveyVariables = await GetSurveyVariables(parameters.SurveyIds, parameters.SurveyVariables, cancellationToken),
            InterviewsCountTotal = report.TotalInterviewsCount,
            InterviewsCountAverage = report.AvgInterviewsCount,
            InterviewingTimeTotal = _timeRepresentationService.GetHoursString(report.TotalInterviewingTime, TimeRepresentationType.DateTimeString),
            InterviewingTimeAverage = _timeRepresentationService.GetHoursString(report.AvgInterviewingTime, TimeRepresentationType.DateTimeString),
            CallCenters = await GetCallCenterNames(parameters.CallCenterIds)
        };

        var data = new ExcelReportData() {
            Items = report.Items.SelectMany(GetItemData),
            Values = GetTemplateCells(values)
        };

        return data;
    }
    
    private IEnumerable<IEnumerable<CellData>> GetItemData(SurveyProductivityReportItem item)
    {
        var result = new List<IEnumerable<CellData>>();
        result.Add(GetTemplateCells(SelectItemData(item)));
        result.AddRange(item.StateItems.Select(SelectStateItemData).Select(GetTemplateCells));

        return result;
    }

    private object SelectItemData(SurveyProductivityReportItem item)
    {
        return new {
            item.PersonId,
            item.PersonName,
            item.InterviewCount,
            AverageTime = _timeRepresentationService.GetHoursString(item.AverageTime, TimeRepresentationType.DateTimeString),
            InterviewTime = _timeRepresentationService.GetHoursString(item.InterviewTime, TimeRepresentationType.DateTimeString)
        };
    }

    private object SelectStateItemData(SurveyProductivityReportStateItem stateItem)
    {
        return new {
            stateItem.StateName,
            stateItem.InterviewCount,
            AverageTime = _timeRepresentationService.GetHoursString(stateItem.AverageTime, TimeRepresentationType.DateTimeString),
            InterviewTime = _timeRepresentationService.GetHoursString(stateItem.InterviewTime, TimeRepresentationType.DateTimeString)
        };
    }
}