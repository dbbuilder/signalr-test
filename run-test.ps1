# PowerShell script to test SignalR
Write-Host "Starting SignalR Test Server..." -ForegroundColor Green
Set-Location "D:\dev2\signalrtest"
Start-Process powershell -ArgumentList "-NoExit", "-Command", "dotnet run"

Start-Sleep 3

Write-Host "Starting SignalR Test Client..." -ForegroundColor Green
Set-Location "D:\dev2\signalrtest\Client"
Start-Process powershell -ArgumentList "-NoExit", "-Command", "dotnet run"

Write-Host "Both server and client are starting in separate windows." -ForegroundColor Yellow
Write-Host "Press any key to continue..." -ForegroundColor Yellow
$null = $Host.UI.RawUI.ReadKey("NoEcho,IncludeKeyDown")
