using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryLogger<T> : ILogger<T>
    {
        public List<string> Errors { get; set; } = new List<string>();
        public List<string> Warnings { get; set; } = new List<string>();

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
        {
            switch (logLevel)
            {
                case LogLevel.Error:
                    Errors.Add(formatter(state, exception));
                    break;
                case LogLevel.Warning:
                    Warnings.Add(formatter(state, exception));
                    break;
            }
        }

        public bool IsEnabled(LogLevel logLevel)
        {
            throw new NotImplementedException();
        }

        public IDisposable BeginScope<TState>(TState state)
        {
            throw new NotImplementedException();
        }
    }
}
