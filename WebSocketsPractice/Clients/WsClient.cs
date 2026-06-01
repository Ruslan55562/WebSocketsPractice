using SocketIOClient;
using SocketIOClient.Common;
using WebSocketPractice.Configuration;

namespace WebSocketPractice.Clients;

public class WsClient
{
    private readonly SocketIO _socket;
    public SocketIO Socket => _socket;

    public WsClient()
    {
        _socket = new SocketIO(
            new Uri(TestSettings.BaseUrl),
            new SocketIOOptions
            {
                Path = "/socket.io/",
                Transport = TransportProtocol.Polling,
                Reconnection = true,
                AutoUpgrade = false
            }

        );
    }

    public async Task ConnectAsync()
    {
        await _socket.ConnectAsync();
    }

    public async Task DisconnectAsync()
    {
        await _socket.DisconnectAsync();
    }
}