dotnet new install Confirmit.Template.Agent
Push-Location $PSScriptRoot
dotnet new agent -n Confirmit.Cati.Agent -o . --force --allow-scripts yes --UpdV1 true
Pop-Location