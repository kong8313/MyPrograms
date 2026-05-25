using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace Confirmit.CatiInterviewer.Api;

public static class InterviewingMetrics
{
    public static readonly Meter Meter = new("Confirmit.CatiInterviewer.Api");

    private static readonly Histogram<double> Interviews;
    private static readonly Histogram<double> FirstPageDisplayTime;
    private static readonly Histogram<double> WaitingTime;
    private static readonly Histogram<double> InternalOperationTime;
    private static readonly Histogram<double> RabbitMqMessageWaitTime;
    private static readonly Histogram<double> RabbitMqMessagePublishTime;

    static InterviewingMetrics()
    {

        Interviews = Meter.CreateHistogram<double>(
            "cati_interview_time_seconds",
            unit: "s",
            description: "Histogram of finished cati interviews and durations in seconds",
            advice: new InstrumentAdvice<double>
            {
                // Prometheus: ExponentialBuckets(1.875, 2, 15)
                HistogramBucketBoundaries = [1.875, 3.75, 7.5, 15.0, 30.0, 60.0, 120.0, 240.0, 480.0, 960.0, 1920.0, 3840.0, 7680.0, 15360.0, 30720.0]
            });

        FirstPageDisplayTime = Meter.CreateHistogram<double>(
            "cati_interview_first_page_display_time_milliseconds",
            unit: "ms",
            description: "Histogram of the difference between the time the system finds and/or connects the CATI call and the time the page is loaded into the CATI interviewer client. In milliseconds.",
            advice: new InstrumentAdvice<double>
            {
                // Prometheus: ExponentialBuckets(15.625, 2, 14)
                HistogramBucketBoundaries = [15.625, 31.25, 62.5, 125.0, 250.0, 500.0, 1000.0, 2000.0, 4000.0, 8000.0, 16000.0, 32000.0, 64000.0, 128000.0]
            });

        WaitingTime = Meter.CreateHistogram<double>(
            "cati_interview_waiting_time_seconds",
            unit: "s",
            description: "The time period between first login into the system, completion of a break or end of the previous call and the start of the next scheduled call. In seconds.",
            advice: new InstrumentAdvice<double>
            {
                // Prometheus: ExponentialBuckets(0.0625, 2, 16)
                HistogramBucketBoundaries = [0.0625, 0.125, 0.25, 0.5, 1.0, 2.0, 4.0, 8.0, 16.0, 32.0, 64.0, 128.0, 256.0, 512.0, 1024.0, 2048.0]
            });

        InternalOperationTime = Meter.CreateHistogram<double>(
            "cati_interviewing_internal_operation_time_milliseconds",
            unit: "ms",
            description: "Histogram of the time spent in internal operations. In milliseconds.",
            advice: new InstrumentAdvice<double>
            {
                // Prometheus: ExponentialBuckets(4, 2, 16)
                HistogramBucketBoundaries = [4.0, 8.0, 16.0, 32.0, 64.0, 128.0, 256.0, 512.0, 1024.0, 2048.0, 4096.0, 8192.0, 16384.0, 32768.0, 65536.0, 131072.0]
            });

        RabbitMqMessageWaitTime = Meter.CreateHistogram<double>(
            "cati_interviewing_rabbitmq_message_wait_time_milliseconds",
            unit: "ms",
            description: "Histogram of the time rabbitmq messages wait in the in-memory queue before being published. In milliseconds.",
            advice: new InstrumentAdvice<double>
            {
                // Prometheus: ExponentialBuckets(4, 2, 16)
                HistogramBucketBoundaries = [4.0, 8.0, 16.0, 32.0, 64.0, 128.0, 256.0, 512.0, 1024.0, 2048.0, 4096.0, 8192.0, 16384.0, 32768.0, 65536.0, 131072.0]
            });

        RabbitMqMessagePublishTime = Meter.CreateHistogram<double>(
            "cati_interviewing_rabbitmq_message_publish_time_milliseconds",
            unit: "ms",
            description: "Histogram of the time it takes to publish a rabbitmq message. In milliseconds.",
            advice: new InstrumentAdvice<double>
            {
                // Prometheus: ExponentialBuckets(1, 2, 16)
                HistogramBucketBoundaries = [1.0, 2.0, 4.0, 8.0, 16.0, 32.0, 64.0, 128.0, 256.0, 512.0, 1024.0, 2048.0, 4096.0, 8192.0, 16384.0, 32768.0]
            });
    }

    public static void InterviewFinished(int companyId, string companyName, double interviewDurationSeconds,
        double firstPageDurationMilliseconds, double waitingTimeSeconds)
    {
        var tags = new TagList
        {
            { "companyId", companyId },
            { "company", companyName }
        };

        Interviews.Record(interviewDurationSeconds, tags);
        FirstPageDisplayTime.Record(firstPageDurationMilliseconds, tags);
        WaitingTime.Record(waitingTimeSeconds, tags);
    }

    public static void InternalOperationFinished(int companyId, string companyName, string operation, double durationMilliseconds)
    {
        var tags = new TagList
        {
            { "companyId", companyId },
            { "company", companyName },
            { "operation", operation }
        };

        InternalOperationTime.Record(durationMilliseconds, tags);
    }

    public static void RabbitMqMessagePublished(double waitDurationMilliseconds, double publishDurationMilliseconds)
    {
        RabbitMqMessageWaitTime.Record(waitDurationMilliseconds);
        RabbitMqMessagePublishTime.Record(publishDurationMilliseconds);
    }
}
