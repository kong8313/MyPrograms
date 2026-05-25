$ErrorActionPreference = "Stop"

try
{ 
	. ".\DeployScripts\ConfirmitUtils.ps1"

	if($configFile -eq $null) {
    $configFile = "Local.Config.ps1"
	}

	$configFilePath = (Get-ScriptDirectory) + "\DeployScripts\$configFile"
	. $configFilePath

	Remove-DeployScriptsDirectory
} 
catch [Exception] 
{ 
    "Failed to run package script: $_.Exception.Message" 
    $_.Exception.StackTrace 
    Exit 1 
}
