namespace Confirmit.CatiInterviewer.Api.DAL.Models;

public class InterviewerPerformanceMetrics : PersonalPerformanceMetrics
{
    public int? LoginSessionDurationInSeconds { get; set; }
    public int? BreakDurationInSeconds { get; set; }
    public int? TotalCompletedInterviews { get; set; }
    public int? CompletesLastHourInCompany { get; set; }
    public int? CallAttemptsLastHourInCompany { get; set; }
    public double? AverageCompletesPerHourInCompany { get; set; }
    public double? AverageCallAttemptsPerHourInCompany { get; set; }
    public double? AverageCallAttemptsPerCompleteInCompany { get; set; }
    public int? SurveyTarget { get; set; }
    public float? SurveyTargetPercentage { get; set; }
}