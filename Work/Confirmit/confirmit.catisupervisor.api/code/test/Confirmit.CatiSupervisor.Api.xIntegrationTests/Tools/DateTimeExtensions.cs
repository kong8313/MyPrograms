using System;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;

public static class DateTimeExtensions
{
    public static DateTime RoundToSeconds(this DateTime dateTime)
    {
        return dateTime.AddTicks(-dateTime.Ticks % TimeSpan.TicksPerSecond);
    }
}