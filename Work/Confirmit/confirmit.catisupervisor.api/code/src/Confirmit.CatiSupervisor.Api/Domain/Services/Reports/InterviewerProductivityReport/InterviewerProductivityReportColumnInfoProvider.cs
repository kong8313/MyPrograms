using System.Collections.Generic;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports;

public class InterviewerProductivityReportColumnInfoProvider
{
    public string GetColumnName(ProductivityReportTemplateColumn column)
    {
        if (!string.IsNullOrEmpty(column.StandardColumnName))
            return column.StandardColumnName;

        var itsColumn = (ProductivityReportTemplateColumnWithStatuses)column;

        return $"its_{string.Join("_", itsColumn.ExtendedStatuses)}";
    }

    public bool IsVisible(ProductivityReportTemplateColumn column)
    {
        if (column is ProductivityReportTemplateColumnWithStatuses columnWithStatuses)
        {
            return columnWithStatuses.Visible;
        }

        return true;
    }

    public Dictionary<string, string> HoursBasedColumns = new Dictionary<string, string>() {
        { "LogOnHours", "LogOnTime"},
        { "WaitingHours", "WaitingTime"},
        { "BreakHoursPaid", "OnBreakTimePaid"},
        { "BreakHoursUnpaid", "OnBreakTimeUnpaid"},
        { "OpenEndReviewHours", "OpenEndReviewDuration"},
        { "PreviewTime", "PreviewDuration"},
        { "WrapTime", "WrapDuration"},
        { "ConnectedTime", "ConnectedDuration"},
        { "InterviewTime", "InterviewDuration"}
    };


}