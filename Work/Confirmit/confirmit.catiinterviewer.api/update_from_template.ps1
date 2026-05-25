if ($args -notcontains "-y") {
Write-Host ""
Write-Host "WARNING: This script uses the manual template update method." -ForegroundColor Yellow
Write-Host "It will overwrite files with --force and may discard your customizations." -ForegroundColor Yellow
Write-Host ""
Write-Host "The recommended approach is to use the Windsurf AI skill instead:"
Write-Host "  1. Open the application repository in Windsurf"
Write-Host "  2. In the Cascade chat panel, ask to 'update from template'"
Write-Host "  3. Cascade will invoke the 'update-template' skill which"
Write-Host "     analyzes template changes and applies them surgically,"
Write-Host "     preserving your customizations."
Write-Host ""

$answer = Read-Host "Do you want to continue with the manual method anyway? (y/N)"
if ($answer -ne "y" -and $answer -ne "Y") {
    Write-Host "Aborted. Use the Windsurf 'update from template' skill instead."
    exit 0
}
}

dotnet new install Confirmit.Template.MicroService
Push-Location $PSScriptRoot
dotnet new micro -n Confirmit.CatiInterviewer.Api -o . -S api/catiinterviewer --force --allow-scripts yes
Pop-Location