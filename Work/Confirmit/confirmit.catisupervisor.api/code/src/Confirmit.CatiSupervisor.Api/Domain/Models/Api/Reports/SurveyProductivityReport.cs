using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;

public class SurveyInfo
{
    public string ProjectId { get; set; }
    public string Name { get; set; }
}

public class SurveyProductivityReport
{
    public int SurveyId { get; set; }
    public string ProjectId { get; set; }
    public string SurveyName { get; set; }
    public List<SurveyProductivityReportItem> Items { get; set; }
    public double AvgInterviewsCount { get; set; }
    public int TotalInterviewsCount { get; set; }
    public int AvgInterviewingTime { get; set; }
    public int TotalInterviewingTime { get; set; }
    public int TotalCount { get; set; }
}

public class SurveyProductivityReportItem
{
    [Key] public int? PersonId { get; set; }
    public string PersonCode { get; set; }
    public string PersonName { get; set; }
    public List<SurveyProductivityReportStateItem> StateItems { get; set; }
    public int TotalInterviewCount { get; set; }
    public int InterviewCount { get; set; }
    public int InterviewTime { get; set; }
    public int AverageTime { get; set; }
}

public class SurveyProductivityReportStateItem
{
    public short? StateId { get; set; }
    public string StateName { get; set; }
    public int InterviewCount { get; set; }
    public int InterviewTime { get; set; }
    public int AverageTime { get; set; }
}

public class SurveyProductivityActiveSurveysParameters
{
    public string[] SurveyIds { get; set; }
    public int[] InterviewerIds { get; set; }
    public int[] CallCenterIds { get; set; }
    public int[] GroupIds { get; set; }
    public int[] StatusCodes { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public DateTime? ShiftStartTime { get; set; }
    public DateTime? ShiftEndTime { get; set; }
}

public class SurveyProductivityReportParameters
{
    public string SurveyId { get; set; }
    public int[] InterviewerIds { get; set; }
    public int[] CallCenterIds { get; set; }
    public int[] GroupIds { get; set; }
    public int[] StatusCodes { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public DateTime? ShiftStartTime { get; set; }
    public DateTime? ShiftEndTime { get; set; }
    public SurveyVariable[] SurveyVariables { get; set; }
}

public class SurveyProductivityReportExcelParameters
{
    public string[] SurveyIds { get; set; }
    public int[] InterviewerIds { get; set; }
    public int[] CallCenterIds { get; set; }
    public int[] GroupIds { get; set; }
    public int[] StatusCodes { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public DateTime? ShiftStartTime { get; set; }
    public DateTime? ShiftEndTime { get; set; }
    public SurveyVariable[] SurveyVariables { get; set; }
}

public class BvSpSurveyProductivityReportParameters
{
    public string SurveySids { get; set; }
    public string PersonSIDs { get; set; }
    public string ITS { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string SurveyDataFilter { get; set; }
    public DateTime? StartShift { get; set; }
    public DateTime? EndShift { get; set; }
    public string CallCenterIds { get; set; }
}