//==== DO NOT MODIFY THIS FILE ====
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Confirmit.Cati.Agent;

public static partial class AgentHostBuilderExtensions
{
    public static IServiceCollection AddLocalServices(
        this IServiceCollection services, 
        HostBuilderContext hostContext)
    {
        services.AddLocalServicesImpl(hostContext);
        return services;
    }

    /// <summary>
    /// Implement method in partial class
    /// </summary>
    /// <param name="services"></param>
    /// <param name="hostContext"></param>
    static partial void AddLocalServicesImpl(
        this IServiceCollection services, 
        HostBuilderContext hostContext);
}