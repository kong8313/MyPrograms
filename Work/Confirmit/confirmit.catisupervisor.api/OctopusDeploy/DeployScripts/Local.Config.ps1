$config = @{
    ApplicationPools = @(
        @{
            Name = "Confirmit.CatiSupervisor.Api";
            FrameworkVersion = "";
			Enable32BitAppOnWin64 = $false
			AppPoolIdentityType = "ApplicationPoolIdentity";
        });
    Site = @{
        Name = "$ConfirmitServerIISWebSite";
        SiteRoot = (Join-Path $ConfirmitServerLocalPathConfirmitProgram "wwwroot");
        AppPoolName = "DefaultAppPool";
        Port = 80
        Application = @{
            Name = "api/catisupervisor";
            AppPoolName = "Confirmit.CatiSupervisor.Api";
            ApplicationRoot = $OctopusOriginalPackageDirectoryPath
        }
        VirtualDirectories = @(
        @{
            Name = "api";
            Path = (Join-Path $ConfirmitServerLocalPathConfirmitProgram "wwwroot");
        });
    };
}