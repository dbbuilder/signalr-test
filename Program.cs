using SignalRTest;
using System.Net.NetworkInformation;

var builder = WebApplication.CreateBuilder(args);

// Add SignalR service
builder.Services.AddSignalR();

// Add hosted service for auto-sending data
builder.Services.AddHostedService<DataSenderService>();

var app = builder.Build();

// Configure SignalR hub endpoint
app.MapHub<DataHub>("/datahub");

// Simple test endpoint to verify server is running
app.MapGet("/", () => "SignalR Test Server is running! Connect to /datahub");

app.Run();
