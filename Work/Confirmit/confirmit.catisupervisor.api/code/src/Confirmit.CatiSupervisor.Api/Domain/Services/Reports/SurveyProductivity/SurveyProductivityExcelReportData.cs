using System;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports.SurveyProductivity;

public class SurveyProductivityExcelReportData
{
    public DateTime CurrentDateTime { get; set; }
    public string DateRange { get; set; }
    public string ShiftRange { get; set; }
    public string SurveyName { get; set; }
    public string CallCenters { get; set; }
    public string InterviewerNames { get; set; }
    public string GroupNames { get; set; }
    public string SurveyVariables { get; set; }
    public int InterviewsCountTotal { get; set; }
    public string InterviewingTimeTotal { get; set; }
    public double InterviewsCountAverage { get; set; }
    public string InterviewingTimeAverage { get; set; }
}