try
{
	
	. ".\DeployScripts\IISConfigurationMethods.ps1"
	SetUpEncryptedConfiguration $null "catiinterviewer" "Confirmit.CatiInterviewer.Api"
#
   . ".\DeployScripts\CatiInterviewerDeploy.ps1"
   SetJwtSecret
   
   $connectionString = "Server={0};Database=ConfirmitCATIV15;UID={1};PWD={2}" -f $CatiDatabaseServerName, $ConfirmitDatabaseUserSystemAdminName, $ConfirmitDatabaseUserSystemAdminPassword
   
   Write-Host "Set interviewer api version in $OctopusActionPackageNuGetPackageVersion"
   UpdateSystemSettingsValue $connectionString 'Setup.InterviewerAPIVersion' $OctopusActionPackageNuGetPackageVersion
   
   # The following commands must be placed last in this script to ensure that the new version 
   # is used correctly and to prevent any issues with it not functioning properly
   . ".\DeployScripts\IISConfiguration.ps1"	
   RestartPool

}
catch [Exception]
{ 
    "Failed to run package script:"
    $_.Exception.Message
    $_.Exception.StackTrace
    Exit -1
}