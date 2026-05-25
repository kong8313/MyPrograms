using System;
using Microsoft.Extensions.Logging;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;

public class InterviewerActivityEventEntity
{
    public LogLevel LogLevel { get; set; }
    public int EventTypeId { get; set; }
    public string EventTypeName { get; set; }
    public int CompanyId { get; set; }
    public string CompanyName { get; set; }
    public string ServerName { get; set; }
    public DateTime StartTime { get; set; }
    public DateTime FinishTime { get; set; }
    public int Duration { get; set; }
    public string ProjectId { get; set; }
    public int? SurveySid { get; set; }
    public int? InterviewerId { get; set; }
    public int? InterviewId { get; set; }
    public string DetailsYaml { get; set; }
    public string Message { get; set; }
}