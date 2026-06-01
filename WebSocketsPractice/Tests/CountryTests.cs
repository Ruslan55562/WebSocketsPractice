using Newtonsoft.Json.Linq;
using WebSocketPractice.Base;
using WebSocketPractice.Helpers;

namespace WebSocketPractice.Tests
{
    [TestFixture]
    public class CountryTests : SocketTestBase
    {
        [Test]
        public async Task GetCountry_ShouldReturnData()
        {
            var tcs = new TaskCompletionSource<string>();

            await Client.Socket.EmitAsync("get_country", [new { data = "Ukraine" }], async response =>
            {
                var element = response.GetValue<System.Text.Json.JsonElement>(0);
                var raw = element.GetRawText();
                var obj = JObject.Parse(raw);
                tcs.TrySetResult(obj["data"]?.ToString() ?? raw);
                await Task.CompletedTask;
            });

            var result = await tcs.Task.WaitWithTimeout(10000);
            TestContext.WriteLine("Received country: " + result);

            Assert.That(result, Is.Not.Null.And.Not.Empty);
        }
    }
}
