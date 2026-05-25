using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Infrastructure;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports;

public class InterviewerProductivityExcelReportService : ExcelReportBaseService<InterviewerProductivityReportParameters, InterviewerProductivityReportExcelData>
{
    public InterviewerProductivityExcelReportService(IServiceProvider services) : base(services)
    {
    }

    protected override string TemplateFileName => "InterviewerProductivityReportTemplate.xlsx";

    protected override int GetTemplateRowIndex(ExcelTemplateFile excelFile)
    {
        var cellName = GetTemplateCellName("value1");
        var rowIndex = excelFile.GetRowIndexOfTemplateCell(cellName).Value;

        return rowIndex;
    }

    protected override string GetSheetName(InterviewerProductivityReportExcelData report)
    {
        if (report.SingleSurveyReport)
            return report.SurveyName;

        return base.GetSheetName(report);
    }

    protected override void AdjustSheet(ExcelTemplateFile excelFile, InterviewerProductivityReportParameters parameters, InterviewerProductivityReportExcelData report)
    {
        var lastColumnIndex = report.Columns.Count();
        excelFile.RemoveColumns(lastColumnIndex);
        MergeCells(excelFile, lastColumnIndex);

        RenameTemplateCells(excelFile, report);
        excelFile.InitTemplateCells();

        UpdateColumnsWidth(excelFile, report);
    }


    protected override CellData GetCellData(string name, double cellValue)
    {
        cellValue = Math.Round(cellValue, 2);
        return base.GetCellData(name, cellValue);
    }

    protected override async Task<ExcelReportData> GetExcelReportData(int companyId, InterviewerProductivityReportParameters parameters, InterviewerProductivityReportExcelData report, CancellationToken cancellationToken)
    {
        var currentLocalDateTime = await GetCurrentLocalDateTime(companyId);
        var values = new Dictionary<string, object>() {
            { "ReportName", $"Interviewer Productivity - {report.TemplateName}" },
            { "CurrentDateTime", currentLocalDateTime },
            { "DateRange", GetDateRange(parameters.StartTime, parameters.EndTime ?? currentLocalDateTime) },
            { "ShiftRange", GetShiftRange(parameters.ShiftStartTime, parameters.ShiftEndTime) },
            { "GroupNames", await GetGroupNames(parameters.GroupIds) },
            { "SurveyNames", report.SingleSurveyReport ? $"{report.SurveyName}({report.ProjectId})" : await GetSurveyNames(parameters.SurveyIds) },
            { "SurveyVariables", await GetSurveyVariables(parameters.SurveyIds, parameters.SurveyVariables, cancellationToken) },
            { "DialTypes", GetDialTypeNames(parameters.DialTypeIds) },
            { "CallCenters", await GetCallCenterNames(parameters.CallCenterIds) }
        };

        foreach (var totalValue in report.TotalValues)
        {
            values.Add($"total_{totalValue.Key}", totalValue.Value);
        }

        return new ExcelReportData {
            Items = report.Items.Select(x => GetTemplateCells(x.Data)),
            Values = GetTemplateCells(values)
        };
    }

    private void RenameTemplateCells(ExcelTemplateFile excelFile, InterviewerProductivityReport report)
    {
        var reportColumns = report.Columns.ToArray();

        for (int i = 0; i < reportColumns.Length; i++)
        {
            var cellName = GetTemplateCellName($"column{i + 1}");
            var cellData = GetCellData(cellName, reportColumns[i].Name);
            excelFile.SetTemplateValue(cellData);
        }

        for (int i = 0; i < reportColumns.Length; i++)
        {
            var cellName = GetTemplateCellName($"value{i + 1}");
            var cellData = GetCellData(cellName, GetTemplateCellName(reportColumns[i].Id));
            excelFile.SetTemplateValue(cellData);
        }

        var hasTotalCount = false;
        for (int i = 0; i < reportColumns.Length; i++)
        {
            var cellName = GetTemplateCellName($"total{i + 1}");

            var cellData = GetCellData(cellName, "");
            if (report.TotalValues.ContainsKey(reportColumns[i].Id))
            {
                cellData = GetCellData(cellName, GetTemplateCellName($"total_{reportColumns[i].Id}"));
            }
            else if (!hasTotalCount)
            {
                hasTotalCount = true;
                cellData = GetCellData(cellName, $"Total: {report.TotalCount}");
            }

            excelFile.SetTemplateValue(cellData);
        }
    }

    private void UpdateColumnsWidth(ExcelTemplateFile excelFile, InterviewerProductivityReport report)
    {
        foreach (var column in report.Columns)
        {
            var cellName = GetTemplateCellName(column.Id);
            var columnIndex = excelFile.GetColumnIndexOfTemplateCell(cellName).Value;
            var width = _columnWidth.TryGetValue(column.Id, out var value) ? value : 15;

            excelFile.SetColumnWidth(columnIndex, width);
        }
    }

    private readonly Dictionary<string, int> _columnWidth = new() {
        { "PersonId", 16 },
        { "PersonName", 30 },
        { "LogOnHours", 18 },
        { "WaitingHours", 19 },
        { "BreakHoursPaid", 22 },
        { "BreakHoursUnpaid", 24 },
        { "OpenEndReviewHours", 19 },
        { "DialingsCount", 12 },
        { "DialingsPerLogOnHours", 25 },
        { "Completes", 12 },
        { "CompletesPerLogOnHours", 25 },
        { "DialingsPerComplete", 23 },
        { "AverageDuration", 39 },
        { "UserConfigurable", 17 },
        { "PreviewTime", 20 },
        { "WrapTime", 17 },
        { "ConnectedTime", 25 },
        { "InterviewTime", 12 },
    };

    private void MergeCells(ExcelTemplateFile excelFile, int columnsCount)
    {
        var reportNameRow = excelFile.GetRowIndexOfTemplateCell("<ReportName>").Value;
        var dateRow = excelFile.GetRowIndexOfTemplateCell("<CurrentDateTime>").Value;
        var dateRangeRow = excelFile.GetRowIndexOfTemplateCell("<DateRange>").Value;
        var shiftRangeRow = excelFile.GetRowIndexOfTemplateCell("<ShiftRange>").Value;
        var groupNamesRow = excelFile.GetRowIndexOfTemplateCell("<GroupNames>").Value;
        var surveyNamesRow = excelFile.GetRowIndexOfTemplateCell("<SurveyNames>").Value;
        var callCentersRow = excelFile.GetRowIndexOfTemplateCell("<CallCenters>").Value;
        var surveyVariablesRow = excelFile.GetRowIndexOfTemplateCell("<SurveyVariables>").Value;
        var dialTypesRow = excelFile.GetRowIndexOfTemplateCell("<DialTypes>").Value;
        var rowBeforeReportTable = excelFile.GetRowIndexOfTemplateCell("<column1>").Value - 1;

        excelFile.MergeCells(reportNameRow, 1, columnsCount);
        excelFile.MergeCells(dateRow, 1, columnsCount);
        excelFile.MergeCells(dateRangeRow, 2, columnsCount);
        excelFile.MergeCells(shiftRangeRow, 2, columnsCount);
        excelFile.MergeCells(groupNamesRow, 2, columnsCount);
        excelFile.MergeCells(surveyNamesRow, 2, columnsCount);
        excelFile.MergeCells(callCentersRow, 2, columnsCount);
        excelFile.MergeCells(surveyVariablesRow, 2, columnsCount);
        excelFile.MergeCells(dialTypesRow, 2, columnsCount);
        excelFile.MergeCells(rowBeforeReportTable, 1, columnsCount);

        excelFile.SaveMergedCells();
    }
}