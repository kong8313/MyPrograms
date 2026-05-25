# Confirmit.CatiInterviewer.Api

## TODO

- Allow the postAction template script to run after template update. On Windows this is the `initrepo.cmd` script. On MacOS this is the `dotnet cake --target=InitMicroServiceRepov2 --dockerLogin=false` script. This MUST be executed after the template has created or updated the repo.
- Run `create_repo_and_build.ps1` or `create_repo_and_build.sh` to create the GitLab repository and TeamCity build.
- Manually start a TeamCity build in the newly created build configuration the first time.

## Local builds

To run the build locally there are a few new pre-reqs

- Docker. e.g. Rancher Desktop
- .NET 8 or newer
- Cake .NET Tool
- GitVersion .NET Tool

Follow the guide on Confluence to learn how to build and update the application based on a template <https://pressganey.atlassian.net/wiki/x/bs35XQ>

## Release process

The release process is based on git tags. Release branches are NOT used anymore.
See this Confluence page for more information <https://pressganey.atlassian.net/wiki/x/R6z5XQ>

## To update Confirmit.CatiInterviewer.Api when there is a new version of the template

1. Make sure you have committed all you changes in the repo. There should NOT be any pending changes

2. Run the update_from_template script from the Confirmit.CatiInterviewer.Api directory. This will install the latest version of the MicroService template and update Confirmit.CatiInterviewer.Api with the latest changes
  `.\update_from_template.ps1` or `./update_from_template.sh`

3. Review changes with your favorite git tool and merge in changes changes that you want to keep. Note that the update will overwrite files that are part of the template so make sure to review the changes so that you don't loose any of your local changes. Commit when you are satisfied with the changes

## Distributed Trace

Customization of trace config can be added to `StartupExtensionsImpl.cs` file.
E.g.

```cs
services.ConfigureOpenTelemetryTracerProvider(c =>
    c.AddEntityFrameworkCoreInstrumentation(c =>
    {
        c.SetDbStatementForText = true;
    }));
```

## Alerts

The template supports alerting based on Prometheus and Loki. Only alerting and recording rules specific to the application can be defined in the application template. See values.yaml for details.

To define alerting to e.g. Slack you must use the horizons-alerts Helm chart
<https://gitlab.com/pgforsta/forsta/forsta-plus/helm-charts/horizons-alerts/-/blob/master/horizons-alerts/values.yaml?ref_type=heads#L27>
Add an Alertmanager config where you specify label selects to match the rules you want to alert on. And target a Slack channel of your choose.

## Restart rules

See <https://pressganey.atlassian.net/wiki/x/YYA_tQ> for more information.

## Nice to know

- Environment variable ASPNETCORE_ENVIRONMENT controls the loading of additional appsettings.json files. It is set for development in Project/Debug properties
- ClientKeyGeneratorSecret is set for development in appsettings.Development.json. In a Kubernetes environment this is loaded from a secret
- A Helm chart definition is now part of the build

## Remarks:
You should not set `Confirmit__Development__Host` as a environment variable on machine level since that would mess up your Cake build.

This variable is ment to be set in local shell session or in IDE Test runner

## Recommended practices

### Pre-development stage

Consider having a design process (a few meetings, discussions, looking into existing code) to flesh-out the significant bits of new service. It might be a good idea to write all findings into a dedicated confluence page - service design page.

### Early stage of the microservice

1. After creating initial microservice from the template run create_repo_and_build.ps1 or create_repo_and_build.sh to create the GitLab repository and TeamCity build.
1. Do all your development on a feature branch. It is an essential part because it helps later to run code reviews and helps with the quality assurance process.
1. Service needs introspection scope to work before being publicly available.
To register scope, create a pull request to the Confirmit.Identity repository (IDP team). Adding scope early on is a vital thing, especially when service needs to be available for the consumers.
Find out who is going to use API and make them aware that they have to register their client with a new scope as well.
1. If the service has a database:
    - Use migrations to evolve a database.
    - Do not modify existing SQL scripts after running the build in TC. Instead, create a new migration.
1. Register service in Confirmit.Dictionary.Api
1. Keep in mind that service is going to be deployed on IIS and to Docker containers. Test if it works in those environments.
