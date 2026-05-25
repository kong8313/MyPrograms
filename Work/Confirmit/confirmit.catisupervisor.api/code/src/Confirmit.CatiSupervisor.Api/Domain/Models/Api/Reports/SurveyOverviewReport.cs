using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Confirmit.CatiSupervisor.Api.Domain.Services.Reports;
using Newtonsoft.Json;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Reports;

public class SurveyOverviewReport
{
    public int TotalCount { get; set; }
    public IEnumerable<SurveyOverviewReportItem> Items { get; set; }
    public double LogOnTimeHoursTotal { get; set; }
    public double WaitingTimeHoursTotal { get; set; }
    public int InterviewsCountTotal { get; set; }
    public double InterviewsPerHourTotal { get; set; }
    public int CompletesCountTotal { get; set; }
    public double CompletesPerHourTotal { get; set; }
    public double InterviewsPerCompletesTotal { get; set; }
    public double AvgCompletedInterviewsDurationMinTotal { get; set; }
}

public class SurveyOverviewReportItem
{
    [Key] 
    public int Id { get; set; }
    public string ProjectId { get; set; }
    public string Name { get; set; }
    public double LogOnTimeHours { get; set; }
    [JsonIgnore] 
    public double LogOnHoursWithoutBreaks { get; set; }
    public double WaitingTimeHours { get; set; }
    public int InterviewsCount { get; set; }
    public double InterviewsPerHour { get; set; }
    public int CompletesCount { get; set; }
    public double CompletesPerHour { get; set; }
    public double InterviewsPerCompletes { get; set; }
    public double AvgCompletedInterviewsDurationMin { get; set; }
}

public class SurveyOverviewReportParameters
{
    public string[] SurveyIds { get; set; }
    public int[] InterviewerIds { get; set; }
    public int[] GroupIds { get; set; }
    public int[] CallCenterIds { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public bool IncludeZeroValues { get; set; }
    public bool ShowDialerAttempts { get; set; }
    public int[] StatusCodes { get; set; }
    public DateTime? ShiftStartTime { get; set; }
    public DateTime? ShiftEndTime { get; set; }
    public SurveyVariable[] SurveyVariables { get; set; }
}

public class SurveyOverviewExcelReportParameters : SurveyOverviewReportParameters
{
    public TimeRepresentationType TimeRepresentationType { get; set; }
}

public class BvSpSurveyOverviewReportParameters
{
    public string SurveySids { get; set; }
    public string PersonSids { get; set; }
    public string CompletedItses { get; set; }
    public bool UseDialer { get; set; }
    public bool HideEmpty { get; set; }
    public DateTime? StartDateTime { get; set; }
    public DateTime? EndDateTime { get; set; }
    public string SurveyDataFilter { get; set; }
    public DateTime? StartShift { get; set; }
    public DateTime? EndShift { get; set; }
    public string CallCenterIds { get; set; }
    public bool IncludeOpenEndReviewTimeInInterviewDuration { get; set; }
}
