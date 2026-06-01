using WebSocketPractice.Base;
using WebSocketPractice.Helpers;

namespace WebSocketPractice.Tests
{
    [TestFixture]
    public class CapitalTests : SocketTestBase
    {
        [Test]
        public async Task GetCapital_ShouldReturnData()
        {
            var tcs = new TaskCompletionSource<string>();

            Client.Socket.On("capital_response", context =>
            {
                tcs.TrySetResult(context.ExtractData());
                return Task.CompletedTask;
            });

            await Client.Socket.EmitAsync("get_capital", [new { data = "Kyiv" }]);

            var result = await tcs.Task.WaitWithTimeout(10000);
            TestContext.WriteLine("Received capital: " + result);

            Assert.That(result, Is.Not.Null.And.Not.Empty);
        }
    }
}
