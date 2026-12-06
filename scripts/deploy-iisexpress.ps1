# Builds React into the API's wwwroot, publishes the API and hosts it on IIS Express (http://localhost:8080).
# Run from the repository root. Set your JWT key first:  $env:Jwt__Key = "<32+ char random string>"
param([int]$Port = 8080)
if (-not $env:Jwt__Key) { Write-Host 'Set $env:Jwt__Key first (32+ chars).' -ForegroundColor Red; exit 1 }

Push-Location frontend; npm install; npm run build; Pop-Location          # -> backend\StudentTeacher.Api\wwwroot
dotnet publish backend\StudentTeacher.Api\StudentTeacher.Api.csproj -c Release -o publish

$iis = "$env:ProgramFiles\IIS Express\iisexpress.exe"
if (-not (Test-Path $iis)) { $iis = "${env:ProgramFiles(x86)}\IIS Express\iisexpress.exe" }
& $iis /path:"$((Resolve-Path publish).Path)" /port:$Port
