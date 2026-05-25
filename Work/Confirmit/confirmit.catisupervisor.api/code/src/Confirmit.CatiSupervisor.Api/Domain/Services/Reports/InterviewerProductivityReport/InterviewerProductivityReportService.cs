using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Infrastructure;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports;

public class InterviewerProductivityReportService : ReportBase
{
    private readonly IProductivityReportTemplateService _productivityReportTemplateService;
    private readonly InterviewerProductivityReportDataProvider _interviewerProductivityReportDataProvider;
    private readonly InterviewerProductivityReportColumnInfoProvider _columnInfoProvider;
    private readonly TimeRepresentationService _timeRepresentationService;

    public InterviewerProductivityReportService(IProductivityReportTemplateService productivityReportTemplateService,
        InterviewerProductivityReportDataProvider interviewerProductivityReportDataProvider,
        InterviewerProductivityReportColumnInfoProvider columnInfoProvider,
        IServiceProvider serviceProvider, TimeRepresentationService timeRepresentationService)
        : base(serviceProvider)
    {
        _productivityReportTemplateService = productivityReportTemplateService;
        _interviewerProductivityReportDataProvider = interviewerProductivityReportDataProvider;
        _columnInfoProvider = columnInfoProvider;
        _timeRepresentationService = timeRepresentationService;
    }

    public async Task<InterviewerProductivityReport> GetReport(int companyId, string userName, InterviewerProductivityReportParameters parameters)
    {
        var template = await GetReportTemplate(parameters.TemplateId);

        var bvParameters = await GetParameters(companyId, userName, template, parameters);
        var reportData = await _interviewerProductivityReportDataProvider.GetData(bvParameters);
        ProcessData(reportData, template);

        return new InterviewerProductivityReport() {
            TemplateName = template.Name,
            Columns = GetReportColumns(template),
            Items = GetReportItems(template, reportData),
            TotalValues = GetTotalValues(template, reportData),
            TotalCount = reportData.Rows.Count
        };
    }
    
    public async Task<IEnumerable<SurveyInfo>> GetActiveSurveys(int companyId, string userName, InterviewerProductivityReportParameters parameters)
    {
        var template = await GetReportTemplate(parameters.TemplateId);

        var bvParameters = await GetParameters(companyId, userName, template, parameters);
        return await _interviewerProductivityReportDataProvider.GetActiveSurveys(bvParameters);
    }
    
    public async Task<InterviewerProductivityReportTemplate> GetReportTemplate(int templateId)
    {
        var templateResult = await _productivityReportTemplateService.GetTemplate(templateId);
        switch (templateResult.Key)
        {
            case InterviewerProductivityReportTemplateServiceCommandResult.NotFound:
                throw new ApiException(HttpStatusCode.NotFound, $"Template with Id {templateId} not found");
            case InterviewerProductivityReportTemplateServiceCommandResult.Forbidden:
                throw new ApiException(HttpStatusCode.Forbidden, $"No permission to access template with id {templateId}");
            case InterviewerProductivityReportTemplateServiceCommandResult.Success:
                return templateResult.Value;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private IEnumerable<InterviewerProductivityReportColumn> GetReportColumns(InterviewerProductivityReportTemplate template)
    {
        return template.Columns.Where(x => _columnInfoProvider.IsVisible(x)).Select(x => new InterviewerProductivityReportColumn() {
            Id = _columnInfoProvider.GetColumnName(x),
            Name = x.DisplayName
        });
    }

    private Dictionary<string, string> GetTotalValues(InterviewerProductivityReportTemplate template, DataTable reportData)
    {
        var totalValues = new Dictionary<string, string>();
        var integerTotalValues = new Dictionary<string, int>();

        var columnsToIgnore = new[] {
            "PersonName", "PersonId", "DisplayName", "Attribute1", "Attribute2", "Attribute3", "Attribute4", "Attribute5", "AverageDuration", "DialingsPerComplete", "CompletesPerLogOnHours", "DialingsPerLogOnHours"
        };
        var columns = template.Columns.Where(x => _columnInfoProvider.IsVisible(x)).ToArray();
        foreach (var column in columns)
        {
            var columnName = _columnInfoProvider.GetColumnName(column);
            if (!columnsToIgnore.Contains(columnName))
                integerTotalValues.Add(columnName, 0);
        }

        var totalCompletedDuration = 0;
        var totalCompletes = 0;
        var totalInterviews = 0;
        var totalWorkingTime = 0;
        foreach (DataRow row in reportData.Rows)
        {
            totalCompletedDuration += (int)row["AverageCompletedInterviewDuration"] * (int)row["Completes"];
            totalCompletes += (int)row["Completes"];
            totalInterviews += (int)row["DialingsCount"];

            var workingTimeSeconds = template.IncludeBreakTimeInCalculations ? (int)row["LogOnTime"] : (int)row["LogOnTime"] - (int)row["OnBreakTimePaid"] - (int)row["OnBreakTimeUnpaid"];
            totalWorkingTime += workingTimeSeconds;

            foreach (var column in columns)
            {
                var columnName = _columnInfoProvider.GetColumnName(column);

                if (!columnsToIgnore.Contains(columnName))
                {
                    var baseColumnName = columnName;
                    if (_columnInfoProvider.HoursBasedColumns.TryGetValue(columnName, out var value))
                        baseColumnName = value;

                    integerTotalValues[columnName] += (int)row[baseColumnName];
                }
            }
        }

        var dialingsPerLogOnHourColumn = columns.SingleOrDefault(x => x.StandardColumnName == "DialingsPerLogOnHours");
        if (dialingsPerLogOnHourColumn != null)
        {
            var value = totalWorkingTime > 0 ? (double)totalInterviews * 3600 / totalWorkingTime : 0.0;
            totalValues.Add(dialingsPerLogOnHourColumn.StandardColumnName, $"{value:F}");
        }

        var completesPerLogOnHourColumn = columns.SingleOrDefault(x => x.StandardColumnName == "CompletesPerLogOnHours");
        if (completesPerLogOnHourColumn != null)
        {
            var value = totalWorkingTime > 0 ? (double)totalCompletes * 3600  / totalWorkingTime : 0.0;
            totalValues.Add(completesPerLogOnHourColumn.StandardColumnName, $"{value:F}");
        }

        var dialingsPerCompleteColumn = columns.SingleOrDefault(x => x.StandardColumnName == "DialingsPerComplete");
        if (dialingsPerCompleteColumn != null)
        {
            var value = totalCompletes > 0 ? (double)totalInterviews / totalCompletes : 0.0;
            totalValues.Add(dialingsPerCompleteColumn.StandardColumnName, $"{value:F}");
        }


        var averageDurationColumn = columns.SingleOrDefault(x => x.StandardColumnName == "AverageDuration");
        if (averageDurationColumn != null)
        {
            var averageDurationSeconds = totalCompletes > 0 ? totalCompletedDuration / totalCompletes : 0;
            totalValues.Add(averageDurationColumn.StandardColumnName, _timeRepresentationService.GetMinutesString(averageDurationSeconds, template.TimeRepresentationType));
        }

        foreach (var column in columns)
        {
            var columnName = _columnInfoProvider.GetColumnName(column);
            if (!columnsToIgnore.Contains(columnName))
            {
                if (_columnInfoProvider.HoursBasedColumns.ContainsKey(columnName))
                    totalValues[columnName] = _timeRepresentationService.GetHoursString(integerTotalValues[columnName], template.TimeRepresentationType);
                else
                    totalValues[columnName] = integerTotalValues[columnName].ToString();
            }
        }

        return totalValues;
    }

    private List<InterviewerProductivityReportItem> GetReportItems(InterviewerProductivityReportTemplate template, DataTable reportData)
    {
        var items = new List<InterviewerProductivityReportItem>();
        foreach (DataRow row in reportData.Rows)
        {
            var item = new InterviewerProductivityReportItem();
            item.Data = new Dictionary<string, object>();
            foreach (var column in template.Columns)
            {
                if (!_columnInfoProvider.IsVisible(column))
                    continue;

                var columnName = _columnInfoProvider.GetColumnName(column);
                var value = row[columnName];

                item.Data.Add(columnName, value);
            }

            items.Add(item);
        }

        return items;
    }

    private async Task<BvInterviewerProductivityReportParameters> GetParameters(int companyId, string userName,
        InterviewerProductivityReportTemplate template, InterviewerProductivityReportParameters parameters)
    {
        var surveyIds = parameters.SurveyIds != null && parameters.SurveyIds.Any() ? await GetSurveyIds(parameters.SurveyIds) : null;
        return new BvInterviewerProductivityReportParameters() {
            CompanyId = companyId,
            UserName = userName,
            TemplateColumns = template.Columns,
            ShowDialerAttempts = template.ShowDialerAttempts,
            IncludeZeroValues = template.IncludeZeroValues,
            SurveyIds = surveyIds,
            InterviewerIds = await GetPersonsListParameters(parameters.GroupIds, parameters.InterviewerIds),
            StartTime = await ConvertTimeToUtc(companyId, parameters.StartTime),
            EndTime = await ConvertTimeToUtc(companyId, parameters.EndTime),
            ShiftStartTime = await ConvertTimeToUtc(companyId, parameters.ShiftStartTime),
            ShiftEndTime = await ConvertTimeToUtc(companyId, parameters.ShiftEndTime),
            SurveyDataFilter = await GetSurveyVariablesFilterString(surveyIds, parameters.SurveyVariables),
            DialTypeIds = parameters.DialTypeIds ?? Array.Empty<int>(),
            CallCenterIds = await GetCallCenterIds(parameters.CallCenterIds, template.ShowDialerAttempts)
        };
    }

    private void ProcessData(DataTable reportData, InterviewerProductivityReportTemplate template)
    {
        foreach (var column in _columnInfoProvider.HoursBasedColumns)
        {
            reportData.Columns.Add(new DataColumn(column.Key, typeof(string)));
        }

        reportData.Columns.Add(new DataColumn("DialingsPerLogOnHours", typeof(double)));
        reportData.Columns.Add(new DataColumn("CompletesPerLogOnHours", typeof(double)));
        reportData.Columns.Add(new DataColumn("DialingsPerComplete", typeof(double)));
        reportData.Columns.Add(new DataColumn("AverageDuration", typeof(string)));

        foreach (DataRow row in reportData.Rows)
        {
            foreach (var column in _columnInfoProvider.HoursBasedColumns)
            {
                row[column.Key] = _timeRepresentationService.GetHoursString((int)row[column.Value], template.TimeRepresentationType);
            }

            var workingTimeSeconds = template.IncludeBreakTimeInCalculations ? (int)row["LogOnTime"] : (int)row["LogOnTime"] - (int)row["OnBreakTimePaid"] - (int)row["OnBreakTimeUnpaid"];
            var workingTimeHours = workingTimeSeconds / 3600.0;
            var completesCount = (int)row["Completes"];
            var dialingsCount = (int)row["DialingsCount"];

            row["DialingsPerLogOnHours"] = workingTimeHours > 0 ? dialingsCount / workingTimeHours : 0;
            row["CompletesPerLogOnHours"] = workingTimeHours > 0 ? completesCount / workingTimeHours : 0;
            row["DialingsPerComplete"] = completesCount > 0 ? dialingsCount / (double)completesCount : 0;

            row["AverageDuration"] = _timeRepresentationService.GetMinutesString((int)row["AverageCompletedInterviewDuration"], template.TimeRepresentationType);
        }
    }
}