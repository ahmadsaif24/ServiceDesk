$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
# Configure the local development environment.
$env:ASPNETCORE_ENVIRONMENT = 'Development'
$env:DOTNET_ENVIRONMENT = 'Development'
function Check-Exit { if ($LASTEXITCODE -ne 0) { throw "Previous command failed ($LASTEXITCODE)." } }
# Restore NuGet dependencies
Write-Host "Restoring NuGet packages..." -ForegroundColor Cyan
dotnet restore .\ServiceDesk.sln
Check-Exit

# Verify that the application compiles
Write-Host "Building solution..." -ForegroundColor Cyan
dotnet build .\ServiceDesk.sln --no-restore
Check-Exit

# Proceed with database configuration
Push-Location .\ServiceDesk.Api
try {
    if (!(Test-Path .\Migrations)) { dotnet ef migrations add InitialCreate; Check-Exit }
    dotnet ef database update
    Check-Exit
} finally { Pop-Location }
Push-Location .\ServiceDesk.Client
try {
    npm.cmd install
    Check-Exit
    npm.cmd run build
    Check-Exit
} finally { Pop-Location }
Write-Host 'Setup complete. Open ServiceDesk.sln and press Ctrl+F5.' -ForegroundColor Green
