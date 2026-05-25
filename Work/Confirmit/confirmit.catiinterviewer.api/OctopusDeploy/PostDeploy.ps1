try
{
	. ".\DeployScripts\ConfirmitUtils.ps1"

	Remove-DeployScriptsDirectory
}
catch [Exception]
{ 
    "Failed to run package script:"
    $_.Exception.Message
    $_.Exception.StackTrace
    Exit -1
}