using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var wsManager = new WebSocketManager();

app.UseWebSockets();

// WebSocket endpoint
app.Map("/ws", async context =>
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = 400;
        return;
    }

    var socket = await context.WebSockets.AcceptWebSocketAsync();
    var clientId = wsManager.AddClient(socket);
    Console.WriteLine($"Client connected: {clientId}");

    var buffer = new byte[1024 * 4];

    try
    {
        while (socket.State == WebSocketState.Open)
        {
            var result = await socket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);

            if (result.MessageType == WebSocketMessageType.Close)
            {
                break;
            }

            var json = Encoding.UTF8.GetString(buffer, 0, result.Count);
            var message = JsonSerializer.Deserialize<Message>(json);

            if (message is not null)
            {
                Console.WriteLine($"{message.User}: {message.Text}");
                await wsManager.BroadcastAsync(message);
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Client {clientId} disconnected: {ex.Message}");
    }
    finally
    {
        wsManager.RemoveClient(clientId);
        await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None);
    }
});

// Health check endpoint
app.MapGet("/health", () => Results.Ok(new { status = "healthy", time = DateTimeOffset.UtcNow }));

app.Run("http://0.0.0.0:5001");
