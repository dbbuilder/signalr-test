using System.Text.Json;
using Microsoft.AspNetCore.SignalR.Client;

namespace SignalRTestClient;

/// <summary>
/// Simple SignalR client that connects to the hub and logs received data
/// Demonstrates how to connect, receive data, and handle connection events
/// </summary>
class Program
{
    private static HubConnection? _connection;

    static async Task Main(string[] args)
    {
        Console.WriteLine("SignalR Test Client Starting...");

        // Build connection to SignalR hub
        // Modify the URL if your server runs on a different port or address
        _connection = new HubConnectionBuilder()
            .WithUrl("http://localhost:5000/datahub") // Changed to HTTP to match server
            .Build();

        // Set up event handlers for receiving data
        SetupEventHandlers();

        try
        {
            // Start the connection
            await _connection.StartAsync();
            Console.WriteLine("Connected to SignalR hub!");
            Console.WriteLine("Waiting for data... Press Ctrl+C to exit.");

            // Keep the client running until Ctrl+C is pressed
            var cts = new CancellationTokenSource();
            Console.CancelKeyPress += (sender, e) =>
            {
                e.Cancel = true;
                cts.Cancel();
            };

            try
            {
                await Task.Delay(-1, cts.Token);
            }
            catch (TaskCanceledException)
            {
                Console.WriteLine("\nShutting down...");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error connecting to hub: {ex.Message}");
        }
        finally
        {
            // Clean up connection
            if (_connection != null)
            {
                await _connection.DisposeAsync();
                Console.WriteLine("Disconnected from SignalR hub.");
            }
        }
    }

    /// <summary>
    /// Configure event handlers for SignalR messages
    /// Add additional handlers here for different message types
    /// </summary>
    private static void SetupEventHandlers()
    {
        if (_connection == null) return;

        // Handle automatic data from DataSenderService
        _connection.On<object>("ReceiveData", (data) =>
        {
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Received data:");
            Console.WriteLine(json);
            Console.WriteLine(new string('-', 50));
        });

        // Handle messages from other clients (if using SendMessage hub method)
        _connection.On<string, string>("ReceiveMessage", (connectionId, message) =>
        {
            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Message from {connectionId}: {message}");
        });

        // Handle connection closed event
        _connection.Closed += (error) =>
        {
            if (error != null)
            {
                Console.WriteLine($"Connection closed with error: {error.Message}");
            }
            else
            {
                Console.WriteLine("Connection closed.");
            }

            // Add automatic reconnection logic here if needed
            // await Task.Delay(5000);
            // await _connection.StartAsync();
            return Task.CompletedTask;
        };
    }
}
