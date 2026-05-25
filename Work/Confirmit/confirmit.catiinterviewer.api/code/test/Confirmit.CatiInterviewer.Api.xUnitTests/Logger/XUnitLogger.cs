using System;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Logger
{
    public class XUnitLogger : ILogger, IDisposable
    {
        private readonly ITestOutputHelper _output;
        private Dictionary<string, object> _context;

        public XUnitLogger(ITestOutputHelper output)
        {
            _output = output;
        }
        
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
        {
            if (logLevel == LogLevel.Error)
            {
                _output.WriteLine(logLevel.ToString() + '\t' + state);
            }

            if (_context != null && _context.ContainsKey("Exception"))
            {
                _output.WriteLine(_context["Exception"].ToString());
            }
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            return true;
        }

        public IDisposable BeginScope<TState>(TState state)
        {
            _context = state as Dictionary<string, object>;
            return this;
        }

        public void Dispose()
        {
            _context = null;
        }
    }
}