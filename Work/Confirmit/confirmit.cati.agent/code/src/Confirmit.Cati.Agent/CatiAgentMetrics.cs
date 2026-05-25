using System.Globalization;
using Confirmit.Cati.Agent.Infrastructure;
using Prometheus;

namespace Confirmit.Cati.Agent;

internal static class CatiAgentMetrics
{
    private static readonly Gauge BackgroundTasksExecutingCount = Metrics.CreateGauge(
        "cati_agent_background_tasks_executing_count",
        "Gauge of the number of executing background tasks",
        new GaugeConfiguration
        {
            LabelNames = GetBackgroundTaskLabelNames()
        });

    private static readonly Counter BackgroundTasksFailedCount = Metrics.CreateCounter(
        "cati_agent_background_tasks_failed_count",
        "Counter of the number of failed background tasks",
        new CounterConfiguration
        {
            LabelNames = GetBackgroundTaskLabelNames()
        });

    private static readonly Histogram BackgroundTasksDuration = Metrics.CreateHistogram(
        "cati_agent_background_tasks_executed_duration_seconds",
        "Histogram of the duration of executed background tasks in seconds",
        new HistogramConfiguration
        {
            LabelNames = GetBackgroundTaskLabelNames(),
            Buckets = Histogram.ExponentialBuckets(0.01, 2.0, 20)
        });

    private static readonly Gauge MessagesHandlingCount = Metrics.CreateGauge(
        "cati_agent_messages_handling_count",
        "Gauge of the number of message broker messages being currently handled",
        new GaugeConfiguration
        {
            LabelNames = GetMessageHandlingLabelNames()
        });

    private static readonly Counter MessagesHandlingFailedCount = Metrics.CreateCounter(
        "cati_agent_messages_handling_failed_count",
        "Counter of the number of failed attempts at handling message broker messages",
        new CounterConfiguration
        {
            LabelNames = GetMessageHandlingLabelNames()
        });

    private static readonly Histogram MessagesHandlingDuration = Metrics.CreateHistogram(
        "cati_agent_messages_handling_duration_seconds",
        "Histogram of the duration of handling message broker messages in seconds",
        new HistogramConfiguration
        {
            LabelNames = GetMessageHandlingLabelNames(),
            Buckets = Histogram.ExponentialBuckets(0.01, 2.0, 20)
        });
    
    public static readonly Gauge LoggedInInterviewersCount = Metrics.CreateGauge(
        "cati_agent_logged_in_interviewers_count",
        "Gauge of the number of logged in interviewers",
        new GaugeConfiguration
        {
            LabelNames = new[]
            {
                "companyId",
                "companyName",
                "interviewerType"
            }
        });
    
    public static readonly Gauge LoggedInSupervisorsCount = Metrics.CreateGauge(
        "cati_agent_logged_in_supervisors_count",
        "Gauge of the number of logged in supervisors",
        new GaugeConfiguration
        {
            LabelNames = new[]
            {
                "companyId",
                "companyName"
            }
        });
    
    internal static readonly Gauge QueuedAsyncOperationsCount = Metrics.CreateGauge( 
        "cati_agent_queued_async_operations_count",
        "Gauge of the number of queued async operations",
        new GaugeConfiguration
        {
            LabelNames = new[]
            {
                "companyId",
                "companyName",
                "asyncOperationType"
            }
        });
    
    internal static readonly Gauge ExecutingAsyncOperationsCount = Metrics.CreateGauge( 
        "cati_agent_executing_async_operations_count",
        "Gauge of the number of executing async operations",
        new GaugeConfiguration
        {
            LabelNames = new[]
            {
                "companyId",
                "companyName",
                "asyncOperationType"
            }
        });
    
    internal static readonly Counter FinishedAsyncOperationsCount = Metrics.CreateCounter( 
        "cati_agent_finished_async_operations_count",
        "Counter of the number of finished async operations",
        new CounterConfiguration
        {
            LabelNames = new[]
            {
                "companyId",
                "companyName",
                "asyncOperationType",
                "asyncOperationState"
            }
        });

    private static string[] GetBackgroundTaskLabelNames() => new[]
    {
        "companyId",
        "companyName",
        "taskType"
    };

    private static string[] GetMessageHandlingLabelNames() => new[]
    {
        "messagetype"
    };

    internal static MetricsTimer BackgroundTaskStarted(int companyId, string companyName, string taskType)
    {
        return new MetricsTimer(
            BackgroundTasksExecutingCount.WithLabels(companyId.ToString(CultureInfo.InvariantCulture), companyName, taskType),
            BackgroundTasksFailedCount.WithLabels(companyId.ToString(CultureInfo.InvariantCulture), companyName, taskType),
            BackgroundTasksDuration.WithLabels(companyId.ToString(CultureInfo.InvariantCulture), companyName, taskType));
    }

    internal static MetricsTimer MessageHandlingStarted(string messageType)
    {
        return new MetricsTimer(
            MessagesHandlingCount.WithLabels(messageType),
            MessagesHandlingFailedCount.WithLabels(messageType),
            MessagesHandlingDuration.WithLabels(messageType));
    }
    
    
}