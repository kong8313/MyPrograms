using Microsoft.Extensions.Logging;
using Xunit.Abstractions;

namespace Confirmit.Cati.Agent.xIntegrationTests.Tools;

public class TestLoggerFactory : ILoggerFactory
{
    private readonly ITestOutputHelper _outputHelper;

    public TestLoggerFactory(ITestOutputHelper outputHelper)
    {
        _outputHelper = outputHelper;
    }

    public void Dispose()
    {
    }

    public ILogger CreateLogger(string categoryName)
    {
        return new TestLogger(_outputHelper);
    }

    public void AddProvider(ILoggerProvider provider)
    {
    }
}