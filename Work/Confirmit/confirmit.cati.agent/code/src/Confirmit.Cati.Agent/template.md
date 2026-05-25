# How to use this template

## ==== DO NOT MODIFY THIS FILE ====
This file describe how to create, update and maintain the project created from the Agent template.
Please put the your project meaningful description into [readme.md](./readme.md) file.
The [readme.md](./readme.md) will become the readme of the built nuget package.

## Template
The purpose of this template is to provide all the plumbing you need to quickly get started creating an agent. Builds and deployments for Octopus and Kubernetes are provided and don't need any changes for most agents. Lifetime handling for the agent is taken care of by background services already in the template.

## Do not modify

All files that are part of the template and normally should not be modified have the header

`//==== DO NOT MODIFY THIS FILE ====`

## AgentSettings

The AgentSettings.cs file can be extended with new settings if needed. See [documentation in file for details](AgentSettings.cs).

## AgentHostBuilderExtensions

If you need to configure additional services for dependency injection in your AgentServiceWorker you need to create a `partial` class named `AgentHostBuilderExtensions` in a file named `AgentHostBuilderExtensionsImpl.cs`

```C#
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Confirmit.Cati.Agent
{
    public static partial class AgentHostBuilderExtensions
    {
        static partial void AddLocalServicesImpl(
            this IServiceCollection services, 
            HostBuilderContext hostContext)
        {

        }
    }
}
```

## Service Workers

If you need a background service doing work in your agent you can build one inheriting [BackgroundServiceX](./BackgroundServiceX.cs).

 Copy the AgentServiceWorker.cs file and give the class and file a new name. e.g. AgentServiceWorker2.

Configure the new agent worker in the AddLocalServicesImpl method in the AgentHostBuilderExtensionsImpl.cs file. [AgentHostBuilderExtensions](#AgentHostBuilderExtensions)

If you need a background service working in a service provider scope you can build one creating a class that implement [IScopedAgentServiceWorker](./IScopedAgentServiceWorker.cs) interface, e.g. call it `ScopedAgentService2` and register it along with [ScopedAgentService](./ScopedAgentService.cs) in the AddLocalServicesImpl method in the AgentHostBuilderExtensionsImpl.cs file. [AgentHostBuilderExtensions](#AgentHostBuilderExtensions)

```C#
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Confirmit.Cati.Agent
{
    public static partial class AgentHostBuilderExtensions
    {
        static partial void AddLocalServicesImpl(this IServiceCollection services, HostBuilderContext hostContext)
        {
            services.AddHostedService<ScopedAgentService<AgentServiceWorker2>>();
            services.AddScoped<AgentServiceWorker2>();
        }
    }
}
```

## Calling Confirmit REST apis

Use `services.AddConfirmitClient` in `AddLocalServicesImpl`to configure Refit clients for Confirmit REST apis.

e.g.

```C#
services.AddConfirmitClient<IPermissionsApi>("metaData");
```