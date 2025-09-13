using Microsoft.AspNetCore.SignalR;
using System.Net.NetworkInformation;

namespace SignalRTest;

/// <summary>
/// Background service that automatically sends data to SignalR clients every 5 seconds
/// Implements IHostedService to run continuously while the application is running
/// </summary>
public class DataSenderService : BackgroundService
{
    private readonly IHubContext<DataHub> _hubContext;
    private readonly ILogger<DataSenderService> _logger;

    public DataSenderService(IHubContext<DataHub> hubContext, ILogger<DataSenderService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    /// <summary>
    /// Main execution loop - runs continuously sending data every 5 seconds
    /// Override the delay interval or add conditions to control when data is sent
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Data sender service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // Create payload with current time and MAC address
                var payload = new
                {
                    Timestamp = DateTime.UtcNow,
                    MacAddress = GetMacAddress(),
                    ServerInfo = Environment.MachineName // Additional server info can be added here
                };

                // Send to all connected SignalR clients
                await _hubContext.Clients.All.SendAsync("ReceiveData", payload, stoppingToken);
                
                _logger.LogInformation($"Sent data at {payload.Timestamp:yyyy-MM-dd HH:mm:ss} UTC");

                // Wait 5 seconds before sending next payload
                // Modify this delay to change the sending frequency
                await Task.Delay(5000, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while sending data");
                // Continue running even if an error occurs
                await Task.Delay(1000, stoppingToken); // Brief delay before retry
            }
        }

        _logger.LogInformation("Data sender service stopped");
    }

    /// <summary>
    /// Gets the MAC address of the first active network interface
    /// Modify this method to get MAC address from a specific interface or handle multiple interfaces
    /// </summary>
    private string GetMacAddress()
    {
        try
        {
            var networkInterface = NetworkInterface.GetAllNetworkInterfaces()
                .FirstOrDefault(ni => ni.OperationalStatus == OperationalStatus.Up 
                                     && ni.NetworkInterfaceType != NetworkInterfaceType.Loopback);

            return networkInterface?.GetPhysicalAddress().ToString() ?? "Unknown";
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not retrieve MAC address");
            return "Error";
        }
    }
}
