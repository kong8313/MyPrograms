//==== DO NOT MODIFY THIS FILE ====
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Confirmit.Cati.Agent;

internal class FileWatcherService<T>(
    ILogger<FileWatcherService<T>> logger,
    IOptions<AgentSettings> agentSettings,
    T fileWatchFilter,
    IHostApplicationLifetime applicationLifetime)
    : BackgroundService
    where T : IFileWatchFilter
{
    protected override async Task ExecuteAsync(
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Starting {FileWatcherService}...", 
            typeof(FileWatcherService<T>).Name);
        cancellationToken.Register(
            () => logger.LogInformation(
                "Stopping {ScopedService}...", 
                typeof(FileWatcherService<T>).Name));
        try
        {
            using (CreateWatcher(
                       agentSettings.Value.MonitorFolder, 
                       fileWatchFilter.Filter))
            {
                while (true)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    await Task.Delay(
                        new TimeSpan(0, 0, 1), 
                        cancellationToken);
                }
            }
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception e)
        {
            logger.LogCritical(e, "{message}", e.Message);
            applicationLifetime.StopApplication();
            throw;
        }
    }

    private FileSystemWatcher CreateWatcher(
        string folder, 
        string fileName)
    {
        logger.LogDebug(
            "Creates file watch handler for file {fileName}.", 
            fileName);
        if (!File.Exists(Path.Combine(folder, fileName)))
            throw new ArgumentException(
                $"Monitoring file {fileName} does not exist.");

        var fw = new FileSystemWatcher(folder, fileName)
        {
            EnableRaisingEvents = true
        };
        fw.Deleted += FileWatchEventHandler;
        return fw;
    }

    private void FileWatchEventHandler(
        object sender, 
        FileSystemEventArgs e)
    {
        logger.LogInformation(
            "Monitored file {name} deleted. Stopping agent...", 
            e.Name);
        applicationLifetime.StopApplication();
    }
}