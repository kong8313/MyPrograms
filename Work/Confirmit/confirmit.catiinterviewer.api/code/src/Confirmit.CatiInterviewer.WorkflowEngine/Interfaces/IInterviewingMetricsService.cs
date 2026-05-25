using System;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Interfaces;

public interface IInterviewingMetricsService
{
    void InterviewFinished(int companyId, string companyName, double interviewDurationSeconds, double displayTimeMilliseconds, double waitingTimeSeconds);
    void InternalOperationFinished(int companyId, string companyName, string operation, TimeSpan duration);
}