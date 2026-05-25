var repoName = "Confirmit.NetCore.Cati.TestFramework";
var appNameShort = "Confirmit.NetCore.Cati.TestFramework".Replace(".", "-").ToLower();
var healthzReadyPath = "";

#load "nuget:?package=Confirmit.Cake.DockerBuild&version=[18.*,19.0.0)"

templateVersion = "11.0.0";

//////////////////////////////////////////////////////////////////////
// ARGUMENTS
//////////////////////////////////////////////////////////////////////
var target = Argument<string>("target", "Default");

//////////////////////////////////////////////////////////////////////
// Unused tasks that must be defined for compatibility with Confirmit.Cake.DockerBuild
//////////////////////////////////////////////////////////////////////
Task("BeforeInstallHelmChart");
Task("BeforeDeleteHelmChart");
Task("RunTestsUsingIngress");
Task("CustomCleanup");
Task("RunAdditionalTasksBeforePromote");

//////////////////////////////////////////////////////////////////////
// TASKS
//////////////////////////////////////////////////////////////////////

Task("Default")
    .IsDependentOn("NuGet");

RunTarget(target);
