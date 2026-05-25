$ErrorActionPreference = "Stop"

try
{ 
	. ".\DeployScripts\ConfirmitUtils.ps1"
	. ".\DeployScripts\WindowsServicesConfiguration.ps1"

	SetUpEncryptedConfiguration $null $null "Confirmit.Cati.Agent"
	
	# NB! Registering the new agent imediately starts a new instance. This must therefore be done at the last possible point in time when all else is said and done
	Write-Host "Installing agent"
	$AgentDeployRegistryPath = Join-Path $ConfirmitServerLocalPathConfirmitData "AgentDeployRegistry"
	if(!(Test-Path -Path $AgentDeployRegistryPath ))
	{
		New-Item $AgentDeployRegistryPath -ItemType Directory
	}

	. ".\DeployScripts\Local.Config.ps1"
	$AgentRegistryFile = $config.Service.AgentExecutable + ".deploy"
	$AgentRegstryFileFullPath = Join-Path $AgentDeployRegistryPath $AgentRegistryFile

	Write-Host "Updating agent registry setting for agent to" $OctopusOriginalPackageDirectoryPath "in file" $AgentRegstryFileFullPath
	$OctopusOriginalPackageDirectoryPath | Out-File $AgentRegstryFileFullPath
	if($ConfirmitOctopusDeployAgentsDisabled)
	{
		Write-Host "Checking to see if this agent should be disabled when deployed with Octopus"
		if($ConfirmitOctopusDeployAgentsDisabled.Contains("Confirmit.Cati.Agent"))
		{
			Write-Host "Disabling this agent for being started by setting 0 instances in registry file"
			"0" | Out-File -Append $AgentRegstryFileFullPath
		}
	}
} 
catch [Exception] 
{ 
    "Failed to run package script: $_.Exception.Message" 
    $_.Exception.StackTrace 
    Exit 1 
}
##
