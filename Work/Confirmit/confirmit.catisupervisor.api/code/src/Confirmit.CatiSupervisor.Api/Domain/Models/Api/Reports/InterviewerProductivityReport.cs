using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.InterviewerProductivityReport;
using Newtonsoft.Json;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;

public class InterviewerProductivityReportColumn
{
    public string Id { get; set; }
    public string Name { get; set; }
}

public class InterviewerProductivityReport
{
    public string TemplateName { get; set; }
    public IEnumerable<InterviewerProductivityReportColumn> Columns { get; set; }
    public int TotalCount { get; set; }
    public IEnumerable<InterviewerProductivityReportItem> Items { get; set; }
    public Dictionary<string, string> TotalValues { get; set; }
}

public class InterviewerProductivityReportExcelData : InterviewerProductivityReport
{
    public string ProjectId { get; }
    public string SurveyName { get; }
    public bool SingleSurveyReport { get; }

    public InterviewerProductivityReportExcelData(InterviewerProductivityReport report) : this(report, null, null, false)
    {
        
    }

    public InterviewerProductivityReportExcelData(InterviewerProductivityReport report, string projectId, string surveyName, bool singleSurvey = true)
    {
        TemplateName = report.TemplateName;
        Columns = report.Columns;
        TotalCount = report.TotalCount;
        Items = report.Items;
        TotalValues = report.TotalValues;

        SingleSurveyReport = singleSurvey;
        ProjectId = projectId;
        SurveyName = surveyName;
    }
}

public class InterviewerProductivityReportItem
{
    [JsonIgnore]
    [Key] 
    public int Id { get; set; }//needed for odata
    public Dictionary<string, object> Data { get; set; }
}

public class InterviewerProductivityReportParameters
{
    public string[] SurveyIds { get; set; }
    public int[] InterviewerIds { get; set; }
    public int[] CallCenterIds { get; set; }
    public int[] GroupIds { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public int TemplateId { get; set; }
    public DateTime? ShiftStartTime { get; set; }
    public DateTime? ShiftEndTime { get; set; }
    public SurveyVariable[] SurveyVariables { get; set; }
    public int[] DialTypeIds { get; set; }
}

public class BvInterviewerProductivityReportParameters
{
    public int CompanyId { get; set; }
    public string UserName { get; set; }
    public IEnumerable<int> SurveyIds { get; set; }
    public IEnumerable<int> InterviewerIds { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public DateTime? ShiftStartTime { get; set; }
    public DateTime? ShiftEndTime { get; set; }
    public List<ProductivityReportTemplateColumn> TemplateColumns { get; set; }
    public bool IncludeZeroValues { get; set; }
    public bool ShowDialerAttempts { get; set; }
    public string SurveyDataFilter { get; set; }
    public int[] DialTypeIds { get; set; }
    public int[] CallCenterIds { get; set; }
}