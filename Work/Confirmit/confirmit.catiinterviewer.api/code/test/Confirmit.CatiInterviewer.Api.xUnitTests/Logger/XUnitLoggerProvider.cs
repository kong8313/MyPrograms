using Microsoft.Extensions.Logging;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Logger
{
    public class XUnitLoggerProvider : ILoggerProvider
    {
        private readonly ITestOutputHelper _outputHelper;
        public XUnitLoggerProvider(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
        }

        public void Dispose()
        {
        }

        public ILogger CreateLogger(string categoryName)
        {
            return new XUnitLogger(_outputHelper);
        }
    }
}