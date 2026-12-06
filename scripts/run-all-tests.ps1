# Run from the repository root:  .\scripts\run-all-tests.ps1
Write-Host "=== Backend: xUnit + Moq ===" -ForegroundColor Cyan
dotnet test backend\StudentTeacher.Tests\StudentTeacher.Tests.csproj --logger "console;verbosity=normal"
if ($LASTEXITCODE -ne 0) { Write-Host "Backend tests FAILED" -ForegroundColor Red; exit 1 }

Write-Host "=== Frontend: Jest + React Testing Library ===" -ForegroundColor Cyan
Push-Location frontend
npm test
$code = $LASTEXITCODE
Pop-Location
if ($code -ne 0) { Write-Host "Frontend tests FAILED" -ForegroundColor Red; exit 1 }
Write-Host "ALL TESTS PASSED" -ForegroundColor Green
