try
{
	
	. ".\DeployScripts\IISConfigurationMethods.ps1"
	SetUpEncryptedConfiguration $null "catisupervisor" "Confirmit.CatiSupervisor.Api"

    . ".\DeployScripts\CatiSupervisorDeploy.ps1"
    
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