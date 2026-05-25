namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public class BvSpSurveyOverviewReportEntity
{
    public int SurveyId { get; set; }
    public string ProjectId { get; set; }
    public string Title { get; set; }
    public int LogOnTime { get; set; }
    public int WaitingTime { get; set; }
    public int OnBreakTimePaid { get; set; }
    public int OnBreakTimeUnpaid { get; set; }
    public int DialingsCount { get; set; }
    public int Completes { get; set; }
    public int AverageCompletedInterviewDuration { get; set; }
}