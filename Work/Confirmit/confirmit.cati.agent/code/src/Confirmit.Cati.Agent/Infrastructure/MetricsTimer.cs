using System;
using System.Diagnostics;
using Prometheus;

namespace Confirmit.Cati.Agent.Infrastructure;

internal class MetricsTimer : IDisposable
{
    private readonly Gauge.Child _inProgressGauge;
    private readonly Counter.Child _failedCounter;
    private readonly Histogram.Child _durationHistogram;
    private readonly Stopwatch _stopwatch; 
    private bool _disposed;
    
    public MetricsTimer(Gauge.Child inProgressGauge, Counter.Child failedCounter, Histogram.Child durationHistogram)
    {
        _inProgressGauge = inProgressGauge;
        _failedCounter = failedCounter;
        _durationHistogram = durationHistogram;
        _stopwatch = Stopwatch.StartNew();
        _inProgressGauge.Inc();
    }
    
    public void Dispose()
    {
        if (!_disposed)
        {
            _inProgressGauge.Dec();
            _stopwatch.Stop();
            _durationHistogram.Observe(_stopwatch.Elapsed.TotalSeconds);
            _disposed = true;
        }
    }
    
    public void Fail()
    {
        if (!_disposed)
        {
            _inProgressGauge.Dec();
            _stopwatch.Stop();
            _durationHistogram.Observe(_stopwatch.Elapsed.TotalSeconds);
            _failedCounter.Inc();
            _disposed = true;
        }
    }
}