using System;
using System.Collections.Generic;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Reports.SurveyOverview;

public class SurveyOverviewExcelReportData
{
    public DateTime CurrentDateTime { get; set; }
    public string DateRange { get; set; }
    public string ShiftRange { get; set; }
    public string InterviewerNames { get; set; }
    public string GroupNames { get; set; }
    public string CallCenters { get; set; }
    public string SurveyVariables { get; set; }
    public int TotalCount { get; set; }
    public string LogOnTimeHoursTotal { get; set; }
    public string WaitingTimeHoursTotal { get; set; }
    public int InterviewsCountTotal { get; set; }
    public double InterviewsPerHourTotal { get; set; }
    public int CompletesCountTotal { get; set; }
    public double CompletesPerHourTotal { get; set; }
    public double InterviewsPerCompletesTotal { get; set; }
    public string AvgCompletedInterviewsDurationMinTotal { get; set; }
}