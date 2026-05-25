# Confirmit.Cati.Agent

## Purpose
- **Background execution for CATI**: Runs continuous, per-company background tasks for the CATI subsystem (synchronization, quota balancing, alerts, metrics collection, etc.).
- **Message processing**: Subscribes to RabbitMQ topics and drives actions such as company synchronization and reviewer updates.

## What it does
- **Bootstraps a long-running host** with logging, configuration, health checks, and metrics.
- **Waits for CATI availability** before starting workloads (`MultimodeBaseURL` and `CatiSqlServerName` must be present).
- **Starts background tasks per company**, coordinating them via application-level SQL locks to ensure single-ownership execution.
- **Listens to RabbitMQ events** and triggers scoped workers with metrics and contextual logging.
- **Exports Prometheus metrics** about background tasks and message handling.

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

## To update Confirmit.Cati.Agent when there is a new version of the template

1. Make sure you have committed all you changes in the repo. There should NOT be any pending changes

2. Run the update_from_template script from the Confirmit.Cati.Agent directory. This will install the latest version of the MicroService template and update Confirmit.Cati.Agent with the latest changes
  `.\update_from_template.ps1` or `./update_from_template.sh`

3. Review changes with your favorite git tool and merge in changes changes that you want to keep. Note that the update will overwrite files that are part of the template so make sure to review the changes so that you don't loose any of your local changes. Commit when you are satisfied with the changes

4. If there was a change in the script **create_repo_and_build.(ps1|sh)** when you did the update then you will need to run this script again to make sure the TeamCity build is updated with any required changes

## Starting Your version of Cati.Agent

1)Edit file \hrz\Confirmit\Data\AgentDeployRegistry\Confirmit.Cati.Agent.dll.deploy write there path to your compile directory.

2) Restart Confirmit Agent Controller Service

## Debugging and using Logs

1) By default logs are not stored locally to c:\confirmit_logs\ as usual. You need to manually set environment variable ASPNETCORE_ENVIRONMENT=Development on your machine to use appsettings.Development.json file, where logging path is set correctly. 

2) To debug Cati.Agent you can attach to process started by Confirmit Agent Controller Service (dotnet process with path from Confirmit.Cati.Agent.dll.deploy file in the command line arguments). 

Also you can start the project from VS to do so:
	
	1. delete file C:\dev\hrz\Confirmit\Data\AgentDeployRegistry\Confirmit.Cati.Agent.dll.deploy and restart Confirmit Agent Controller Service (Service will not start Cati.Agent)
	2. add launchSettings.json file to the poject properties 
		{
		  "profiles": {
			"Confirmit.Cati.Agent": {
			  "commandName": "Project",
			  "commandLineArgs": "--Confirmit:Agent:AgentId=x --Confirmit:Agent:MonitorFolder=\"C:\\Temp\\agentmonitors\" --Confirmit:Logging:Path=\"c:\\confirmit_logs\"",
			  "environmentVariables": {
			  }
			}
		  }
		}
	3. create empty files C:\Temp\agentmonitors\all.monitor and C:\Temp\agentmonitors\x.monitor

	4. Start the project from VS, it should be started without exceptions. This methods also solves the problem with logging path (it is set in launchSettings.json)

	Starting Agent from VS is dangerous because Agent will no longer run in Background. After debugging it is better to return \hrz\Confirmit\Data\AgentDeployRegistry\Confirmit.Cati.Agent.dll.deploy file back (Otherwice some functions of Cati system may not work).

## Usage of template

See [project documentation file](code/src/Confirmit.Cati.Agent/readme.md) for details.

## Alerts

The template supports alerting based on Prometheus and Loki. Only alerting and recording rules specific to the application can be defined in the application template. See values.yaml for details.

To define alerting to e.g. Slack you must use the horizons-alerts Helm chart
<https://gitlab.com/pgforsta/forsta/forsta-plus/helm-charts/horizons-alerts/-/blob/master/horizons-alerts/values.yaml?ref_type=heads#L27>
Add an Alertmanager config where you specify label selects to match the rules you want to alert on. And target a Slack channel of your choose.

## KEDA (Kubernetes Event-driven Autoscaling)

<https://keda.sh>
