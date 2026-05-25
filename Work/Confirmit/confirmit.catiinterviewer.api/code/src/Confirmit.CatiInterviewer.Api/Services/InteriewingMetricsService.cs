using System;
using Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;

namespace Confirmit.CatiInterviewer.Api.Services;

public class InterviewingMetricsService : IInterviewingMetricsService
{
    public void InterviewFinished(int companyId, string companyName, double interviewDurationSeconds, double displayTimeMilliseconds, double waitingTimeSeconds)
    {
        InterviewingMetrics.InterviewFinished(companyId, companyName, interviewDurationSeconds, displayTimeMilliseconds, waitingTimeSeconds);
    }

    public void InternalOperationFinished(int companyId, string companyName, string operation, TimeSpan duration)
    {
        InterviewingMetrics.InternalOperationFinished(companyId, companyName, operation, duration.TotalMilliseconds);
    }
}
