using System;

namespace Confirmit.CatiInterviewer.Api.Services.MessageBroker;

internal static class PublishLoopHeartbeatTracker
{
    static PublishLoopHeartbeatTracker()
    {
        // Consider loop healthy for the first 5 minutes after startup.
        MarkLoopIterationCompleted();
    }

    public static DateTimeOffset LastIterationUtc { get; private set; }

    public static void MarkLoopIterationCompleted() => LastIterationUtc = DateTimeOffset.UtcNow;
}
