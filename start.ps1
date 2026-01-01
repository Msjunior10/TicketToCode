# Stop any running dotnet processes
Get-Process -Name "dotnet" -ErrorAction SilentlyContinue | Stop-Process -Force -ErrorAction SilentlyContinue
Start-Sleep -Seconds 2

Write-Host "========================================" -ForegroundColor Green
Write-Host "  Starting TicketToCode Projects" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host ""

# Start API
Write-Host "[1/2] Starting API..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd 'C:\Users\matai\OneDrive\Skrivbord\TicketToCode\TicketToCode.Api'; Write-Host 'API Starting...' -ForegroundColor Green; dotnet run"

# Wait
Start-Sleep -Seconds 5

# Start Blazor
Write-Host "[2/2] Starting Blazor..." -ForegroundColor Cyan
Start-Process powershell -ArgumentList "-NoExit", "-Command", "cd 'C:\Users\matai\OneDrive\Skrivbord\TicketToCode\TicketToCode.Blazor'; Write-Host 'Blazor Starting...' -ForegroundColor Cyan; dotnet run"

# Wait for servers
Write-Host ""
Write-Host "Waiting for servers to start (15 seconds)..." -ForegroundColor Yellow
Start-Sleep -Seconds 15

# Open browsers
Write-Host ""
Write-Host "Opening browsers..." -ForegroundColor Green
Start-Process "http://localhost:5116"
Start-Sleep -Seconds 2
Start-Process "https://localhost:7206/swagger"

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  Projects Started!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
Write-Host "API: https://localhost:7206/swagger" -ForegroundColor White
Write-Host "Blazor: http://localhost:5116" -ForegroundColor White
Write-Host ""
Write-Host "Check the PowerShell windows for status." -ForegroundColor Yellow
