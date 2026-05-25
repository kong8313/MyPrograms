. ".\DeployScripts\ConfigurationFileUtils.ps1"

function SetJwtSecret(){
    
    $pathToAppsettings = Join-Path $OctopusOriginalPackageDirectoryPath "appsettings.json"
    $generatorKey = $ConfirmitSiteIdentityClientKeyGeneratorSecret
    $settingKey = "Jwt"
    $clientId = "Confirmit.CatiInterviewer.Api.Jwt"

    $appSettings = Get-Content -Raw -Path $pathToAppsettings | ConvertFrom-Json
        
    $clientSecret = CreateSecret $generatorKey $clientId
    Write-Host "Info: Setting value to '$settingKey' section to 'Secret' key"
    $appSettings.Confirmit.Authentication.($settingKey).Secret = $clientSecret
        
    Write-Host "Info: Saving to: $($pathToAppsettings)"
    $appSettings | ConvertTo-Json -Depth 100 | Format-Json | Set-Content -Path $pathToAppsettings    
};

function RestartPool(){
	$siteConfig = $config.Site
	$appConfig = $siteConfig.Application
    $appPoolName = $appConfig.AppPoolName
    Write-Info "Restarting AppPool $appPoolName..."
    Restart-WebAppPool $appPoolName
};

function UpdateSystemSettingsValue($connectionString, $settingName, $settingValue){
  $query = "UPDATE [dbo].[BvSystemSettings] SET [Value] = @Value WHERE [SystemName] = @Name"

	$conn = New-Object System.Data.SqlClient.SQLConnection
	$conn.ConnectionString=$connectionString
	$conn.Open()
	$cmd = New-Object system.Data.SqlClient.SqlCommand($query, $conn)
    $cmd.Parameters.Add("@Value", $settingValue) | Out-Null
    $cmd.Parameters.Add("@Name", $settingName) | Out-Null
	$cmd.ExecuteNonQuery() | Out-Null
	$conn.Close()
};
