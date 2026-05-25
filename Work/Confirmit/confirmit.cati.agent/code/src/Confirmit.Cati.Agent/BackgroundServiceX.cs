//==== DO NOT MODIFY THIS FILE ====
using System;
using System.Threading;
using Microsoft.Extensions.Hosting;

namespace Confirmit.Cati.Agent;

/// <summary>
/// Base class for implementing a long-running <see cref="IHostedService"/>.
/// </summary>
public abstract class BackgroundServiceX 
    : IHostedService, 
      IDisposable
{
    private System.Threading.Tasks.Task _executingTask;
    private readonly CancellationTokenSource _stoppingCts = new ();

    /// <summary>
    /// This method is called when the <see cref="IHostedService"/> starts. The implementation should return a task that represents
    /// the lifetime of the long-running operation(s) being performed.
    /// </summary>
    /// <param name="stoppingToken">Triggered when <see cref="IHostedService.StopAsync(CancellationToken)"/> is called.</param>
    /// <returns>A <see cref="System.Threading.Tasks.Task"/> that represents the long-running operations.</returns>
    protected abstract System.Threading.Tasks.Task ExecuteAsync(
        CancellationToken stoppingToken);

    /// <summary>
    /// Triggered when the application host is ready to start the service.
    /// </summary>
    /// <param name="cancellationToken">Indicates that the start process has been aborted.</param>
    public virtual System.Threading.Tasks.Task StartAsync(
        CancellationToken cancellationToken)
    {
        // Store the task we're executing
        _executingTask = ExecuteAsync(_stoppingCts.Token);

        // If the task is completed then return it, this will bubble cancellation and failure to the caller
        if (_executingTask.IsCompleted)
        {
            return _executingTask;
        }

        // Otherwise it's running
        return System.Threading.Tasks.Task.CompletedTask;
    }

    /// <summary>
    /// Triggered when the application host is performing a graceful shutdown.
    /// </summary>
    /// <param name="cancellationToken">Indicates that the shutdown process should no longer be graceful.</param>
    public virtual async System.Threading.Tasks.Task StopAsync(
        CancellationToken cancellationToken)
    {
        // Stop called without start
        if (_executingTask == null)
        {
            return;
        }

        if (_executingTask.IsFaulted && _executingTask.Exception != null)
            throw _executingTask.Exception;

        try
        {
            // Signal cancellation to the executing method
            await _stoppingCts.CancelAsync();
        }
        finally
        {
            // Wait until the task completes or the stop token triggers
            await System.Threading.Tasks.Task.WhenAny(
                _executingTask, 
                System.Threading.Tasks.Task.Delay(
                    Timeout.Infinite, cancellationToken));
        }

    }

    private bool _disposed = false;

    public virtual void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        if (disposing)
        {
            if (_executingTask is { IsFaulted: true })
            {
                return;
            }
            _stoppingCts.Cancel();
        }
        
        _stoppingCts.Dispose();
        _disposed = true;
    }
}