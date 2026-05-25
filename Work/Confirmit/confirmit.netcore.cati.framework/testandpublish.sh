#!/bin/bash
set -e # Exit immediately if any command fails

dotnet test code --no-restore --no-build --configuration Release --logger "console;verbosity=normal" --verbosity normal

if [[ -n "$Forsta__Build__NuGetTargetUrl" && -n "$Forsta__Build__NuGetPackagePushApiKey" ]]; then
    if ls /artifacts/*.symbols.nupkg 1> /dev/null 2>&1; then
        dotnet nuget push /artifacts/*.symbols.nupkg --source "$Forsta__Build__NuGetTargetUrl" --api-key "$Forsta__Build__NuGetPackagePushApiKey" --skip-duplicate
    else
        dotnet nuget push /artifacts/*.nupkg --source "$Forsta__Build__NuGetTargetUrl" --api-key "$Forsta__Build__NuGetPackagePushApiKey" --skip-duplicate
    fi
fi
