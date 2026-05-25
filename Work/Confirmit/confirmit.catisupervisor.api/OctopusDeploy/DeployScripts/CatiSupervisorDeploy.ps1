function RestartPool(){
	$siteConfig = $config.Site
	$appConfig = $siteConfig.Application
    $appPoolName = $appConfig.AppPoolName
    Write-Info "Restarting AppPool $appPoolName..."
    Restart-WebAppPool $appPoolName
}