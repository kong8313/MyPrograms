var repoName = "Confirmit.CatiSupervisor.Api";
var appNameShort = "catisupervisor-api";
var healthzReadyPath = "healthz/ready";

#tool "dotnet:?package=GitVersion.Tool&version=6.7.0"
#load "nuget:?package=Confirmit.Cake.DockerBuild&version=[18.*,19.0.0)"

templateVersion = "16.4.2";

//////////////////////////////////////////////////////////////////////
// ARGUMENTS
//////////////////////////////////////////////////////////////////////

var target = Argument<string>("target", "Default");

// To add extra configmaps or secrets as ENV variables to the integration test pod
// extraConfigMapRefs.Add("px-benchmark-api");
// extraSecretRefs.Add("px-benchmark-api");

//////////////////////////////////////////////////////////////////////
// TASK TARGETS
//////////////////////////////////////////////////////////////////////

// Add dependent tasks that will run before the helm chart is installed
// This can be a good place to initialize the helmChartValuesYaml variable if it uses e.g. version information
Task("BeforeInstallHelmChart");

// Add dependent tasks that will run integration/end2end tests and before the Helm chart is deleted
Task("BeforeDeleteHelmChart");

//Not used for MicroService Api
Task("RunTestsUsingIngress");

// Use this task to add cleanup steps for resources deployed as part of the build
// This task will be called as part of the Cleanup step in TeamCity and will always run. Even if build fails
// e.g. Delete additional Helm chart installed by the build
Task("CustomCleanup");
// Task("CustomCleanup")
//     .IsDependentOn("SetVersionInfo")
//     .WithCriteria(() => FileExists("./.kube/config"))
//     .Does(() => 
// {
//     try
//     {
//         DeleteHelmChart($"{GetHelmReleaseName()}-horizonsisa-api");
//     }
//     catch {}
// });

// Add dependent tasks that will run after the application is deployed with Octopus
// When the RunTestsUsingOctopusPackage task and dependencies has completed the application version will be rolled back in Octopus
// Enable RunIntegrationTestContainerTargetOctopusPackage task to run all integration tests that is run using the Kubernetes deployed app also using the Octopus deployed app
Task("RunTestsUsingOctopusPackage");
    // .IsDependentOn("RunIntegrationTestContainerTargetOctopusPackage");
// Add dependent tasks that will run after all other tasks, but before the PromoteClientApp task
// This is the place to add additional tasks that needs to run to validate the build before it is promoted to SaaS
// The promote to SaaS is still only done if --promote=true and the version number is not a pre-release version number
Task("RunAdditionalTasksBeforePromote");

// Default task to run. You can optionally add tasks before and after the ClientApp task
Task("Default")
    .IsDependentOn("MicroServiceApi");

//////////////////////////////////////////////////////////////////////
// EXECUTION
//////////////////////////////////////////////////////////////////////

RunTarget(target);