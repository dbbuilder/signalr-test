using Microsoft.AspNetCore.SignalR;

namespace SignalRTest;

/// <summary>
/// SignalR Hub for broadcasting data to connected clients
/// Hub methods can be called from clients, and server can send data to clients
/// </summary>
public class DataHub : Hub
{
    /// <summary>
    /// Called when a client connects to the hub
    /// Override to add custom connection logic (logging, authentication, etc.)
    /// </summary>
    public override async Task OnConnectedAsync()
    {
        Console.WriteLine($"Client connected: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }

    /// <summary>
    /// Called when a client disconnects from the hub
    /// Override to add custom disconnection logic (cleanup, logging, etc.)
    /// </summary>
    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        Console.WriteLine($"Client disconnected: {Context.ConnectionId}");
        await base.OnDisconnectedAsync(exception);
    }

    /// <summary>
    /// Example hub method that clients can call
    /// Add custom methods here for client-to-server communication
    /// </summary>
    public async Task SendMessage(string message)
    {
        Console.WriteLine($"Received message from {Context.ConnectionId}: {message}");
        // Broadcast message to all connected clients
        await Clients.All.SendAsync("ReceiveMessage", Context.ConnectionId, message);
    }
}
