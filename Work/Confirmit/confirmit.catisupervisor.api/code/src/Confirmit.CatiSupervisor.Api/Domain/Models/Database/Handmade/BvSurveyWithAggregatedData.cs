using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;

public class BvSurveyWithAggregatedData : BvSurvey
{
    public int TotalSampleSize { get; set; }
    public int FreshSampleInterviewsCount { get; set; }
    public int ScheduledInterviewsCount { get; set; }
    public int CompletedInterviewsCount { get; set; }
    public int ActiveInterviewsCount { get; set; }
    public int AppointmentInterviewsCount { get; set; }
    public string StateGroupName { get; set; }
    public string ScheduleName { get; set; }
}