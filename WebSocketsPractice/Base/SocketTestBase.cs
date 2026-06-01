using WebSocketPractice.Clients;

namespace WebSocketPractice.Base
{
    public abstract class SocketTestBase
    {
        protected WsClient Client { get; private set; }

        [SetUp]
        public async Task SetUp()
        {
            Client = new WsClient();
            await Client.ConnectAsync();
        }

        [TearDown]
        public async Task TearDown()
        {
            await Client.DisconnectAsync();
        }
    }
}
