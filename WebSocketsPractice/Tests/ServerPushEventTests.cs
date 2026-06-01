using Newtonsoft.Json.Linq;
using WebSocketPractice.Base;
using WebSocketPractice.Helpers;

namespace WebSocketsPractice.Tests
{
    [TestFixture]
    public class ServerPushEventTests : SocketTestBase
    {
        [Test]
        public async Task Receive_ServerPushEvent()
        {
            var tcs = new TaskCompletionSource<string>();

            Client.Socket.On("some_server_push_event", context =>
            {
                var element = context.GetValue<System.Text.Json.JsonElement>(0);
                var raw = element.GetRawText();
                var obj = JObject.Parse(raw);
                tcs.TrySetResult(obj["data"]?.ToString() ?? raw);
                return Task.CompletedTask;
            });

            var result = await tcs.Task.WaitWithTimeout(10000);
            TestContext.WriteLine("Received push event: " + result);

            Assert.That(result, Is.Not.Null.And.Not.Empty);
        }
    }
}
