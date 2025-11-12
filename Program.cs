using System.Net.WebSockets;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Habilita WebSockets
app.UseWebSockets();

// Rota dedicada para o servidor WebSocket
app.Map("/ws", async context =>
{
    if (context.WebSockets.IsWebSocketRequest)
    {
        using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
        await EchoLoop(webSocket);
    }
    else
    {
        context.Response.StatusCode = 400;
    }
});

app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();

// Função que lida com as mensagens do cliente
static async Task EchoLoop(WebSocket webSocket)
{
    var buffer = new byte[1024 * 4];

    while (webSocket.State == WebSocketState.Open)
    {
        var result = await webSocket.ReceiveAsync(
            new ArraySegment<byte>(buffer), CancellationToken.None);

        if (result.MessageType == WebSocketMessageType.Close)
        {
            await webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
        }
        else
        {
            // Apenas "ecoar" a mensagem de volta (para teste)
            var receivedText = Encoding.UTF8.GetString(buffer, 0, result.Count);
            var echoText = $"Servidor recebeu: {receivedText}";
            var echoBytes = Encoding.UTF8.GetBytes(echoText);

            await webSocket.SendAsync(
                new ArraySegment<byte>(echoBytes),
                WebSocketMessageType.Text,
                true,
                CancellationToken.None);
        }
    }
}
