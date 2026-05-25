using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

namespace Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;

public class InterviewerActivityEvent : BaseInterviewerActivityEvent, IInterviewerActivityEvent
{
    /// <summary>
    /// Provides the ability to measure the duration of the event activity.
    /// </summary>
    private readonly Stopwatch _stopWatch = new Stopwatch();

    private TimeSpan? _customDuration;

    /// <summary>
    /// Gets or sets the duration of activity event.
    /// </summary>
    public TimeSpan Duration
    {
        get => _customDuration ?? _stopWatch.Elapsed;
        set => _customDuration = value;
    }
        
    public string DetailsYaml => DetailsToYaml();

    /// <summary>
    /// Initializes a new instance of the ManagementActivityEvent class.
    /// Starts the activity duration counter.
    /// </summary>
    public InterviewerActivityEvent(int companyId, int interviewerId, [CallerMemberName] string eventName = ""): base(companyId, interviewerId, eventName)
    {
        StartTime = DateTime.UtcNow;

        _stopWatch.Start();
    }

    /// <summary>
    /// Finishes the activity event and stops the event duration counter.
    /// </summary>
    public void Finish()
    {
        _stopWatch.Stop();
    }

    /// <summary>
    /// Determines whether this event is currently measuring the duration.
    /// </summary>
    /// <returns>
    /// <c>true</c> if this instance is active; otherwise, <c>false</c>.
    /// </returns>
    public bool IsRunning()
    {
        return _stopWatch.IsRunning;
    }

    public void SetData(object details)
    {
        Details = details;
    }
    
    public void UpdateEventPropertiesFromTask(BvTasks task, string projectId)
    {
        if (task == null)
            return;

        InterviewerId = task.PersonSid;
        InterviewId = task.InterviewId;
        SurveySid = task.SurveySid;
        ProjectId = projectId;
    }
    
    public void UpdateEventPropertiesFromTask(int interviewerId, int interviewId, int surveyId, string projectId)
    {
        InterviewerId = interviewerId;
        InterviewId = interviewId;
        SurveySid = surveyId;
        ProjectId = projectId;
    }
}