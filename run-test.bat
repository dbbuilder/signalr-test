@echo off
echo Starting SignalR Test Server...
cd /d D:\dev2\signalrtest
start cmd /k "dotnet run"
timeout /t 3 /nobreak

echo Starting SignalR Test Client...
cd /d D:\dev2\signalrtest\Client
start cmd /k "dotnet run"

echo Both server and client are starting in separate windows.
echo Close this window when done testing.
pause
