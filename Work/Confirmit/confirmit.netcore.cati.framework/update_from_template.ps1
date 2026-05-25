dotnet new install Confirmit.Template.NuGet
Push-Location $PSScriptRoot
dotnet new nuget -n Confirmit.NetCore.Cati.Framework -o . --force --allow-scripts yes
Pop-Location
