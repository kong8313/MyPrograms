//==== DO NOT MODIFY THIS FILE ====
using System;
using System.Threading.Tasks;
using Confirmit.NetCore.Client.ServiceResolving;
using Serilog;
using Microsoft.Extensions.Hosting;

namespace Confirmit.Cati.Agent;

internal class Program
{
    /// <summary>
    /// CommandLine usage: dotnet Confirmit.Cati.Agent.dll --Confirmit:Agent:AgentId=name123 --Confirmit:Agent:MonitorFolder=c:\temp
    /// Environment variables: Confirmit__Agent__AgentId and Confirmit__Agent__MonitorFolder can be set as environment variables instead of as command line arguments
    /// </summary>
    /// <param name="args"></param>
    /// <returns></returns>
    public static async Task<int> Main(string[] args)
    {
        try
        {
            Log.Logger = new LoggerConfiguration()
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .CreateLogger();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to configure logger: {ex}");
            return 1;
        }

        try
        {
            ApplicationStartupActions.UpdateDatabase();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to upgrade database: {ex}");
            return 1;
        }

        try
        {
            var uriResolver = await UriResolverFactory.CreateServiceUriResolver("Confirmit.Cati.Agent");
            var builder = AgentHostBuilder.Build(args, uriResolver);
            await builder.RunConsoleAsync();
            return 0;
        }
        catch (OperationCanceledException)
        {
            return 2;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Confirmit.Cati.Agent stopped: {ex}");
            Log.Logger.Fatal(ex, "Confirmit.Cati.Agent stopped");
            return 3;
        }
    }
}