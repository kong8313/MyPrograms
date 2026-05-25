using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;

namespace Confirmit.Cati.Agent.xUnitTests.Stubs
{
    /// <summary>
    /// Simple in-memory logger used by unit tests to assert logged messages.
    /// </summary>
    internal class TestLogger<T> : ILogger<T>
    {
        private readonly ConcurrentQueue<LogEntry> _entries = new();

        public IReadOnlyCollection<LogEntry> Entries => _entries.ToArray();

        public IDisposable BeginScope<TState>(TState state) => NullScope.Instance;

        public bool IsEnabled(LogLevel logLevel) => true;

        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
        {
            if (formatter == null)
                throw new ArgumentNullException(nameof(formatter));

            var message = formatter(state, exception);
            _entries.Enqueue(new LogEntry(logLevel, message, exception));
        }

        public bool Contains(LogLevel level, string substring)
        {
            return _entries.Any(entry =>
                entry.Level == level && entry.Message.Contains(substring, StringComparison.OrdinalIgnoreCase));
        }

        public int Count(LogLevel level, string substring)
        {
            return _entries.Count(entry =>
                entry.Level == level && entry.Message.Contains(substring, StringComparison.OrdinalIgnoreCase));
        }

        internal record LogEntry(LogLevel Level, string Message, Exception Exception);

        private sealed class NullScope : IDisposable
        {
            public static readonly NullScope Instance = new();
            public void Dispose()
            {
            }
        }
    }
}
