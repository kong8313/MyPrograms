using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Services.Reports;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Xunit;

namespace Confirmit.CatiSupervisor.Api.xUnitTests;

public class TimeRepresentationTests
{
    TimeRepresentationService service;
    public TimeRepresentationTests()
    {
        service = new TimeRepresentationService();
    }

    [Theory]
    [InlineData("0.00", 1)]
    [InlineData("0.00", 10)]
    [InlineData("0.01", 20)]
    [InlineData("0.03", 100)]
    [InlineData("1.00", 3600)]
    [InlineData("342.94", 1234567)]
    public void HoursNumberRepresentation(string expected, int actualSeconds)
    {
        var actual = service.GetHoursString(actualSeconds, TimeRepresentationType.Decimal);

        Assert.Equal(expected, actual);
    }
    
    [Theory]
    [InlineData("00:00:01", 1)]
    [InlineData("00:00:10", 10)]
    [InlineData("00:00:20", 20)]
    [InlineData("00:01:40", 100)]
    [InlineData("01:00:00", 3600)]
    [InlineData("342:56:07", 1234567)]
    public void HoursStringRepresentation(string expected, int actualSeconds)
    {
        var actual = service.GetHoursString(actualSeconds, TimeRepresentationType.DateTimeString);

        Assert.Equal(expected, actual);
    }
    
    [Theory]
    [InlineData("0.02", 1)]
    [InlineData("0.17", 10)]
    [InlineData("0.33", 20)]
    [InlineData("1.67", 100)]
    [InlineData("60.00", 3600)]
    [InlineData("20576.12", 1234567)]
    public void MinutesNumberRepresentation(string expected, int actualSeconds)
    {
        var actual = service.GetMinutesString(actualSeconds, TimeRepresentationType.Decimal);

        Assert.Equal(expected, actual);
    }
    
    [Theory]
    [InlineData("00:00:01", 1)]
    [InlineData("00:00:10", 10)]
    [InlineData("00:00:20", 20)]
    [InlineData("00:01:40", 100)]
    [InlineData("00:59:00", 3540)]
    [InlineData("342:56:07", 1234567)]
    public void MinutesStringRepresentation(string expected, int actualSeconds)
    {
        var actual = service.GetMinutesString(actualSeconds, TimeRepresentationType.DateTimeString);

        Assert.Equal(expected, actual);
    }
}