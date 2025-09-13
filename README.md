# SignalR Test Implementation Guide

## Project Overview
This project contains a minimal SignalR implementation with:
- **Server**: ASP.NET Core web application with SignalR hub
- **Auto-sender**: Background service that broadcasts data every 5 seconds
- **Client**: Console application that receives and logs data

## Project Structure
```
D:\dev2\signalrtest\
├── Program.cs                      # Server startup and configuration
├── SignalRTest.csproj             # Server project file
├── DataHub.cs                     # SignalR hub for client connections
├── DataSenderService.cs           # Background service for auto-sending data
└── Client\
    ├── Program.cs                 # Client console application
    └── SignalRTest.Client.csproj  # Client project file
```

## Implementation Steps

### 1. Run the Server
```bash
cd D:\dev2\signalrtest
dotnet restore
dotnet run
```
- Server will start on `http://localhost:5000`
- Navigate to `http://localhost:5000` to verify server is running
- Auto-sender will begin broadcasting data every 5 seconds

### 2. Run the Client
Open a new terminal:
```bash
cd D:\dev2\signalrtest\Client
dotnet restore
dotnet run
```
- Client will connect to the SignalR hub
- Will display received data in JSON format
- Press Ctrl+C to exit

### 3. Quick Test (Alternative)
Run the provided batch file or PowerShell script:
```bash
# Windows Command Prompt
D:\dev2\signalrtest\run-test.bat

# PowerShell
D:\dev2\signalrtest\run-test.ps1
```

### 4. Expected Output

**Server Console:**
```
info: Microsoft.Hosting.Lifetime[14] Now listening on: http://localhost:5000
Client connected: abc123def456
Sent data at 2025-09-12 10:15:30 UTC
Sent data at 2025-09-12 10:15:35 UTC
```

**Client Console:**
```
SignalR Test Client Starting...
Connected to SignalR hub!
[10:15:30] Received data:
{
  "timestamp": "2025-09-12T10:15:30.1234567Z",
  "macAddress": "1A2B3C4D5E6F",
  "serverInfo": "DESKTOP-ABC123"
}
--------------------------------------------------
```

## Key Components Explained

### DataHub.cs
- **Purpose**: Central hub for SignalR connections
- **Extension Points**: 
  - Add authentication in `OnConnectedAsync()`
  - Add custom client-callable methods
  - Implement user groups or rooms

### DataSenderService.cs
- **Purpose**: Background service for automatic data broadcasting
- **Customization Points**:
  - Change sending interval (currently 5 seconds)
  - Modify payload structure
  - Add conditional sending logic
  - Filter which clients receive data

### Client Program.cs
- **Purpose**: Console client for receiving SignalR messages
- **Extension Points**:
  - Add automatic reconnection logic
  - Send messages back to server
  - Handle different message types
  - Add GUI interface

## Configuration Options

### Server URL Configuration
- **Development**: `https://localhost:5001` or `http://localhost:5000`
- **Production**: Update both server and client URLs accordingly
- **CORS**: Add CORS configuration if accessing from web browsers

### Sending Frequency
Modify the delay in `DataSenderService.cs`:
```csharp
await Task.Delay(5000, stoppingToken); // 5 seconds
await Task.Delay(1000, stoppingToken); // 1 second
await Task.Delay(60000, stoppingToken); // 1 minute
```

### Payload Customization
Extend the payload object in `DataSenderService.cs`:
```csharp
var payload = new
{
    Timestamp = DateTime.UtcNow,
    MacAddress = GetMacAddress(),
    ServerInfo = Environment.MachineName,
    // Add your custom fields here:
    CpuUsage = GetCpuUsage(),
    MemoryUsage = GetMemoryUsage(),
    CustomData = "Your data here"
};
```

## Troubleshooting

### Common Issues

**Client cannot connect:**
- Verify server is running
- Check firewall settings
- Ensure correct URL in client (http vs https)
- Check for port conflicts

**SSL/HTTPS issues:**
- For development, accept the self-signed certificate
- Or change client URL to use `http://localhost:5000`

**No data received:**
- Check server logs for errors
- Verify `DataSenderService` is running
- Check network connectivity

### Development Tips

**Adding Authentication:**
```csharp
// In Program.cs
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options => { /* JWT config */ });

// In DataHub.cs
[Authorize]
public class DataHub : Hub
```

**Adding Logging:**
```csharp
// In Program.cs
builder.Logging.AddConsole();
builder.Logging.SetMinimumLevel(LogLevel.Debug);
```

**Adding CORS for web clients:**
```csharp
// In Program.cs
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.WithOrigins("http://localhost:3000")
               .AllowAnyHeader()
               .AllowAnyMethod()
               .AllowCredentials();
    });
});
app.UseCors();
```

## Next Steps

1. **Add Web Client**: Create HTML/JavaScript client for browser testing
2. **Database Integration**: Store sent data in database
3. **User Management**: Implement user authentication and authorization
4. **Message Queuing**: Add Redis backplane for scaling across multiple servers
5. **Error Handling**: Implement comprehensive error handling and recovery
6. **Monitoring**: Add application insights and health checks
7. **Docker Support**: Containerize the application for deployment

## Testing

### Manual Testing
1. Start server
2. Start multiple clients
3. Verify all clients receive the same data
4. Test client disconnection/reconnection

### Unit Testing Framework
```csharp
// Add to test project
<PackageReference Include="Microsoft.AspNetCore.SignalR.Client" Version="8.0.0" />
<PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" Version="8.0.0" />
```

This implementation provides a solid foundation for SignalR communication with clear extension points for additional functionality.
