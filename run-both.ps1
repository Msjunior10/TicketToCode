# Run both projects
Write-Host "=== Starting TicketToCode Projects ===" -ForegroundColor Green

# Start API in background job
Write-Host "`n[1/2] Starting API..." -ForegroundColor Cyan
$apiJob = Start-Job -ScriptBlock {
    Set-Location "C:\Users\matai\OneDrive\Skrivbord\TicketToCode\TicketToCode.Api"
    dotnet run 2>&1
}

# Wait a bit
Start-Sleep -Seconds 3

# Start Blazor in background job  
Write-Host "[2/2] Starting Blazor..." -ForegroundColor Cyan
$blazorJob = Start-Job -ScriptBlock {
    Set-Location "C:\Users\matai\OneDrive\Skrivbord\TicketToCode\TicketToCode.Blazor"
    dotnet run 2>&1
}

Write-Host "`nBoth projects are starting..." -ForegroundColor Yellow
Write-Host "API Job ID: $($apiJob.Id)" -ForegroundColor White
Write-Host "Blazor Job ID: $($blazorJob.Id)" -ForegroundColor White

# Wait and check output
Start-Sleep -Seconds 10

Write-Host "`n=== API Output ===" -ForegroundColor Green
Receive-Job -Id $apiJob.Id

Write-Host "`n=== Blazor Output ===" -ForegroundColor Green  
Receive-Job -Id $blazorJob.Id

Write-Host "`nOpening browsers..." -ForegroundColor Yellow
Start-Process "http://localhost:5116"
Start-Process "https://localhost:7206/swagger"

Write-Host "`nTo see live output, run:" -ForegroundColor Gray
Write-Host "  Receive-Job -Id $($apiJob.Id) -Keep" -ForegroundColor Gray
Write-Host "  Receive-Job -Id $($blazorJob.Id) -Keep" -ForegroundColor Gray
