using System;
using Confirmit.NetCore.Cati.Framework.ActivityLogging.Model;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;

public interface IInterviewerActivityEvent : IActivityEvent
{
    /// <summary>
    /// Gets or sets the start time of the event.
    /// </summary>
    DateTime StartTime { get; set; }

    /// <summary>
    /// Gets or sets the duration of activity event.
    /// </summary>
    TimeSpan Duration { get; }

    int? InterviewId { get; set; }
    
    int? InterviewerId { get; set; }
    
    int? SurveySid { get; set; }
    
    string ProjectId { get; set; }

    string DetailsYaml { get; }

    int CompanyId { get; set; }
}