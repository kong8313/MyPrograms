using System;
using Confirmit.CatiSupervisor.Api.Domain.Services.Reports;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xIntegrationTests.Tools;

public class TimeRepresentationAssertion
{
    private readonly TimeRepresentationService _timeRepresentationService;

    public TimeRepresentationAssertion()
    {
        _timeRepresentationService = new TimeRepresentationService();
    }

    public void AssertHoursEqual(TimeSpan expectetimeSpan, object actual, TimeRepresentationType type)
    {
        AssertHoursEqual((int)expectetimeSpan.TotalSeconds, actual, type);
    }

    public void AssertHoursEqual(int expectedSeconds, object actual, TimeRepresentationType type)
    {
        var expected = _timeRepresentationService.GetHoursString(expectedSeconds, type);

        Assert.Equal(expected, (string)actual);
    }

    public void AssertMinutesEqual(int expectedSeconds, object actual, TimeRepresentationType type)
    {
        var expected = _timeRepresentationService.GetMinutesString(expectedSeconds, type);

        Assert.Equal(expected, (string)actual);
    }
}