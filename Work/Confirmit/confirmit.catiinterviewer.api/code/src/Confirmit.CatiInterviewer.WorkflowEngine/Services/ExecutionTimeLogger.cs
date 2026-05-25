using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Services
{
    public class ExecutionTimeLogger : IDisposable
    {
        private static readonly AsyncLocal<ConcurrentQueue<(string key, TimeSpan duration)>> _timings = 
            new AsyncLocal<ConcurrentQueue<(string, TimeSpan)>>();
        
        private readonly string _description;
        private readonly Stopwatch _timer;

        public ExecutionTimeLogger([CallerMemberName]string description = null)
        {
            _description = description;
            _timer = Stopwatch.StartNew();
        }

        public static void Reset()
        {
            _timings.Value = new ConcurrentQueue<(string, TimeSpan)>();
        }

        public static string GetCurrentTimings()
        {
            if ((_timings?.Value?.Count ?? 0) > 0)
            {
                return string.Join(Environment.NewLine, _timings.Value.Select(x => 
                    $"{x.key}: {(int)x.duration.TotalMilliseconds} ms"));
            }

            return null;
        }

        public void Dispose()
        {
            if (_timings.Value == null)
            {
                Reset();
            }
            
            _timings.Value.Enqueue((_description, _timer.Elapsed));
        }
    }
}