# Start TicketToCode Projects - Both together
Write-Host "Starting TicketToCode projects together..." -ForegroundColor Green

# Start both in background jobs
$apiJob = Start-Job -ScriptBlock {
    Set-Location $using:PSScriptRoot\TicketToCode.Api
    dotnet run
}

$blazorJob = Start-Job -ScriptBlock {
    Set-Location $using:PSScriptRoot\TicketToCode.Blazor
    Start-Sleep -Seconds 3
    dotnet run
}

Write-Host "`nBoth projects are starting in the background..." -ForegroundColor Yellow
Write-Host "API Job ID: $($apiJob.Id)" -ForegroundColor Cyan
Write-Host "Blazor Job ID: $($blazorJob.Id)" -ForegroundColor Cyan

# Wait for servers to start
Write-Host "`nWaiting for servers to start (15 seconds)..." -ForegroundColor Yellow
Start-Sleep -Seconds 15

# Open browser
Write-Host "`nOpening browser..." -ForegroundColor Green
Start-Process "http://localhost:5116"
Start-Process "https://localhost:7204"

Write-Host "`nDone! Both projects are running." -ForegroundColor Green
Write-Host "API: https://localhost:7206/swagger" -ForegroundColor White
Write-Host "Blazor: http://localhost:5116 or https://localhost:7204" -ForegroundColor White
Write-Host "`nTo stop both projects, run: Stop-Job -Id $($apiJob.Id),$($blazorJob.Id); Remove-Job -Id $($apiJob.Id),$($blazorJob.Id)" -ForegroundColor Gray