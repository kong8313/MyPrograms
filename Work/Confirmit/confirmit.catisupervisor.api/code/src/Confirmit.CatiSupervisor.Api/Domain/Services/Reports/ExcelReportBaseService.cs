using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;
using Confirmit.CatiSupervisor.Api.Domain.Services.Surveys;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports;

public abstract class ExcelReportBaseService<TParameters, TReport>
{
    private const int MaximumSheetNameLength = 29;

    private readonly InterviewersQueries _interviewersQueries;
    private readonly PersonGroupQueries _personGroupQueries;
    private readonly TimeService _timeService;
    private readonly SurveyQuestionService _surveyQuestionService;
    private readonly ICallCentersProvider _callCentersProvider;
    private readonly SurveyService _surveyService;
    protected readonly TimeRepresentationService _timeRepresentationService;
    
    protected ExcelReportBaseService(IServiceProvider services)
    {
        _interviewersQueries = services.GetService<InterviewersQueries>();
        _personGroupQueries = services.GetService<PersonGroupQueries>();
        _timeService = services.GetService<TimeService>();
        _surveyQuestionService = services.GetService<SurveyQuestionService>();
        _callCentersProvider = services.GetService<ICallCentersProvider>();
        _surveyService = services.GetService<SurveyService>();
        _timeRepresentationService = services.GetService<TimeRepresentationService>();
    }

    public async Task<Stream> CreateExcelFileForReport(int companyId, TParameters parameters, TReport[] report, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        using (var excelFile = new ExcelTemplateFile())
        {
            await excelFile.Init(TemplateFileName);

            var templateRowIndex = GetTemplateRowIndex(excelFile);

            AdjustReportTemplate(excelFile, parameters, report);

            await FillReportData(excelFile, companyId, parameters, report, templateRowIndex, cancellationToken);

            return excelFile.GetFileStream();
        }
    }

    public async Task<Stream> CreateExcelFileForReport(int companyId, TParameters parameters, TReport report, CancellationToken cancellationToken)
    {
        return await CreateExcelFileForReport(companyId, parameters, [report], cancellationToken);
    }

    protected abstract string TemplateFileName { get; }
    protected abstract int GetTemplateRowIndex(ExcelTemplateFile excelFile);

    protected abstract Task<ExcelReportData> GetExcelReportData(int companyId, TParameters parameters, TReport report, CancellationToken cancellationToken);

    protected virtual string GetSheetName(TReport report)
    {
        return "Sheet1";
    }

    protected virtual void AdjustSheet(ExcelTemplateFile excelFile, TParameters parameters, TReport report)
    {
        
    }

    private async Task FillReportData(ExcelTemplateFile excelFile, int companyId, TParameters parameters, TReport[] reports, int templateRowIndex, CancellationToken cancellationToken)
    {
        excelFile.SetFirstSheet();
        foreach (var report in reports)
        {
            excelFile.InitTemplateCells();

            var reportData = await GetExcelReportData(companyId, parameters, report, cancellationToken);
            FillReportData(excelFile, reportData, templateRowIndex);

            excelFile.SetNexSheet();
        }
    }

    private void AdjustReportTemplate(ExcelTemplateFile excelFile, TParameters parameters, TReport[] reports)
    {
        var sheetNames = new Dictionary<string, int>();
        foreach (var report in reports)
        {
            var sheetName = GetSheetName(report);
            sheetName = sheetName.Substring(0, Math.Min(sheetName.Length, MaximumSheetNameLength));

            if (sheetNames.ContainsKey(sheetName))
            {
                var index = sheetNames[sheetName];
                sheetNames[sheetName]++;
                sheetName += index;
            }
            else
            {
                sheetNames.Add(sheetName, 1);
            }

            excelFile.AddSheet(sheetName);
        }

        excelFile.DeleteFirstSheet();

        excelFile.SetFirstSheet();
        foreach (var report in reports)
        {
            excelFile.InitTemplateCells();

            AdjustSheet(excelFile, parameters, report);

            excelFile.SetNexSheet();
        }
    }

    protected void FillReportData(ExcelTemplateFile excelFile, ExcelReportData reportData, int templateRowIndex)
    {
        foreach (var cell in reportData.Values)
        {
            excelFile.SetTemplateValue(cell);
        }

        var rowIndex = templateRowIndex + 1;
        foreach (var item in reportData.Items)
        {
            excelFile.AddTemplateRow(item, rowIndex++);
        }

        excelFile.RemoveRow(templateRowIndex);
        excelFile.RecalculateRowIndexes();
    }

    protected IEnumerable<CellData> GetTemplateCells(Dictionary<string, object> dictionary)
    {
        return dictionary.Keys.Select(key => GetCellData(key, dictionary[key]));
    }

    protected IEnumerable<CellData> GetTemplateCells(object obj)
    {
        return obj.GetType().GetProperties().Select(prop => GetCellData(prop.Name, prop.GetValue(obj)));
    }

    protected string GetTemplateCellName(string propertyName)
    {
        return $"<{propertyName}>";
    }

    private CellData GetCellData(string name, object cellValue)
    {
        name = GetTemplateCellName(name);
        if (cellValue is int)
            return GetCellData(name, (int)cellValue);
        if (cellValue is double)
            return GetCellData(name, (double)cellValue);
        if (cellValue is DateTime)
            return GetCellData(name, (DateTime)cellValue);

        return GetCellData(name, cellValue?.ToString());
    }

    protected CellData GetCellData(string name, string cellValue)
    {
        return new CellData() {
            Name = name,
            Type = CellValues.String,
            Value = cellValue
        };
    }

    private CellData GetCellData(string name, int cellValue)
    {
        return new CellData() {
            Name = name,
            Type = CellValues.Number,
            Value = cellValue.ToString()
        };
    }

    private CellData GetCellData(string name, DateTime? cellValue)
    {
        return new CellData() {
            Name = name,
            Value = cellValue != null ? cellValue.Value.ToOADate().ToString(CultureInfo.InvariantCulture) : "",
            Type = cellValue != null ? CellValues.Number : CellValues.String
        };
    }

    protected virtual CellData GetCellData(string name, double cellValue)
    {
        return new CellData() {
            Name = name,
            Type = CellValues.Number,
            Value = cellValue.ToString(CultureInfo.InvariantCulture)
        };
    }

    protected async Task<string> GetInterviewerNames(int[] interviewerIds)
    {
        if (interviewerIds == null || !interviewerIds.Any())
            return "";

        var names = await _interviewersQueries.GetInterviewerNamesByIds(interviewerIds);

        return String.Join(", ", names);
    }

    protected string GetDateRange(DateTime? startTime, DateTime? endTime)
    {
        var dateRange = "";

        if (startTime != null)
            dateRange += $"From {startTime.Value.ToString("MMMM dd, yyyy HH:mm")} ";

        if (endTime != null)
            dateRange += $"To {endTime.Value.ToString("MMMM dd, yyyy HH:mm")}";

        return dateRange;
    }

    protected string GetShiftRange(DateTime? startTime, DateTime? endTime)
    {
        var dateRange = "";

        if (startTime != null)
            dateRange += $"From {startTime.Value.ToString("HH:mm")} ";

        if (endTime != null)
            dateRange += $"To {endTime.Value.ToString("HH:mm")}";

        return dateRange;
    }

    protected async Task<string> GetSurveyNames(string[] projectIds)
    {
        if (projectIds == null || !projectIds.Any())
            return "All";
        
        var surveys = await _surveyService.GetBaseSurveyDataList(projectIds);
        
        return String.Join(", ", surveys.Select(x => $"{x.Name}({x.ProjectId})"));
    }
    
    protected async Task<string> GetCallCenterNames(int[] callCenterIds)
    {
        var allCallCenters = await _callCentersProvider.GetCallCentersForCurrentUser();
        if (callCenterIds != null && callCenterIds.Any())
        {
            allCallCenters = allCallCenters.Where(x=> callCenterIds.Contains(x.Id)).ToList();
        }

        var callCenterNames = allCallCenters.Select(x => x.Name);

        return String.Join(", ", callCenterNames);
    }

    protected string GetDialTypeNames(int[] dialTypeIds)
    {
        if (dialTypeIds?.Length == 1)
        {
            if (dialTypeIds[0] == (int)DialType.Landline)
            {
                return "Landline";
            }

            return "Cellphone";
        }

        return "";
    }

    protected async Task<string> GetSurveyVariables(string[] surveyIds, SurveyVariable[] surveyVariables, CancellationToken cancellationToken)
    {
        if (surveyIds == null || surveyIds.Length != 1 || surveyVariables == null || surveyVariables.Length == 0)
            return "";

        var projectId = surveyIds.Single();
        var questionNames = surveyVariables.Select(x => x.Name);
        var questions = await _surveyQuestionService.GetSurveyQuestions(projectId, true, questionNames, cancellationToken);

        return StringService.Join("; ", surveyVariables.Select(variable =>
        {
            var answerDescription = questions.FirstOrDefault(x => x.Id == variable.Name)?.Answers?.FirstOrDefault(x => x.Code == variable.Value)?.Text;

            return $"{variable.Name}={answerDescription ?? variable.Value}";
        }));
    }

    protected async Task<string> GetGroupNames(int[] groupIds)
    {
        if (groupIds == null || !groupIds.Any())
            return "";

        var names = await _personGroupQueries.GetGroupNamesByIds(groupIds);

        return String.Join(", ", names);
    }

    protected async Task<DateTime> GetCurrentLocalDateTime(int companyId)
    {
        return await _timeService.GetCurrentLocalDateTime(companyId);
    }
}