using WebSocketPractice.Base;
using WebSocketPractice.Helpers;
using WebSocketPractice.Models.Responses;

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
                var element = context.GetValue<System.Text.Json.JsonElement>(0);
                tcs.TrySetResult(element.GetRawText());
                return Task.CompletedTask;
            });

            await Client.Socket.EmitAsync("get_capital", [new { data = "Kyiv" }]);

            var json = await tcs.Task.WaitWithTimeout(10000);
            var capitalResponse = System.Text.Json.JsonSerializer.Deserialize<CapitalResponse>(json);

            Assert.Multiple(() =>
            {
                Assert.That(capitalResponse.Count, Is.EqualTo(1), "Capital response count should be 1");
                Assert.That(capitalResponse.Data.Id, Is.EqualTo(1), "Capital.Id should be 1");
                Assert.That(capitalResponse.Data.Name, Is.EqualTo("Kyiv"), "Capital.Name should be 'Kyiv'");
                Assert.That(capitalResponse.Data.Population, Is.EqualTo(2884000), "Capital.Population should be 2884000");
            });
        }
    }
}
