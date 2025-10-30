using System.Net.WebSockets;
using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

List<WebSocket> clients = new();

app.UseWebSockets();

app.Map("/ws", async (HttpContext context) =>
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = 400;
        return;
    }

    using var ws = await context.WebSockets.AcceptWebSocketAsync();
    clients.Add(ws);
    Console.WriteLine("➡️ VR client connected.");

    var buffer = new byte[4 * 1024];

    while (ws.State == WebSocketState.Open)
    {
        var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
        if (result.MessageType == WebSocketMessageType.Close)
        {
            break;
        }

        var msg = Encoding.UTF8.GetString(buffer, 0, result.Count);
        Console.WriteLine("📥 Input received: " + msg);

        // Simple processing logic: send back a scene_update
        var sceneUpdate = new
        {
            type = "scene_update",
            timestamp = DateTime.UtcNow,
            payload = new
            {
                message = "Hello from server",
                ticks = DateTime.UtcNow.Ticks
            }
        };

        var json = System.Text.Json.JsonSerializer.Serialize(sceneUpdate);
        var bytes = Encoding.UTF8.GetBytes(json);

        await ws.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, CancellationToken.None);
    }

    Console.WriteLine("❌ VR client disconnected.");
});

app.Run("http://0.0.0.0:5000");
