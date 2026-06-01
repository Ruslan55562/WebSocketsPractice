using WebSocketPractice.Base;
using WebSocketPractice.Helpers;
using WebSocketPractice.Models.Responses;

namespace WebSocketPractice.Tests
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
                tcs.TrySetResult(element.GetRawText());
                return Task.CompletedTask;
            });

            var json = await tcs.Task.WaitWithTimeout(10000);
            var pushEvent = System.Text.Json.JsonSerializer.Deserialize<PushEvent>(json);

            Assert.Multiple(() =>
            {
                Assert.That(pushEvent.Count, Is.GreaterThan(0), "PushEvent.Count should be greater than 0");
                Assert.That(pushEvent.Data, Is.EqualTo("Server generated event"), "PushEvent.Data should be 'Server generated event'");
            });
        }
    }
}
