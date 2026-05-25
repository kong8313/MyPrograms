using System;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Extensions;

public static class TimeSpanExtensions
{
    public static int GetIntTotalSeconds(this TimeSpan timeSpan) => timeSpan.TotalSeconds > 0 ? (int)Math.Round(timeSpan.TotalSeconds) : 0;
}