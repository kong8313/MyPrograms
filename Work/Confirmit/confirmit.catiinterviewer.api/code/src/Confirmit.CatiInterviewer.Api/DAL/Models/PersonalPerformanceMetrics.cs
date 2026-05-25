namespace Confirmit.CatiInterviewer.Api.DAL.Models;

public class PersonalPerformanceMetrics
{
    public int? AverageCallConnectedTimeInSeconds { get; set; }
    public int? AverageWrapTimeInSeconds { get; set; }
    public int? CallAttempts { get; set; }
    public double? CallAttemptsPerHour { get; set; }
    public bool? IsCallAttemptsPerHourAboveAverage { get; set; }
    public double? CallAttemptsPerComplete { get; set; }
    public bool? IsCallAttemptsPerCompleteAboveAverage { get; set; }
    public int? CallsConnected { get; set; }
    public int? CallConnectedTimeInSeconds { get; set; }
    public int? Refusals { get; set; }
    public int? AppointmentsMade { get; set; }
    public int? CompletedInterviews { get; set; }
    public double? CompletedInterviewsPerHour { get; set; }
    public bool? IsCompletedInterviewsPerHourAboveAverage { get; set; }
    public int? TotalInterviewDurationInSeconds { get; set; }
}