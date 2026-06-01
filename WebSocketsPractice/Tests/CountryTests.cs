using WebSocketPractice.Base;
using WebSocketPractice.Helpers;
using WebSocketPractice.Models.Responses;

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
                tcs.TrySetResult(element.GetRawText());
                await Task.CompletedTask;
            });

            var json = await tcs.Task.WaitWithTimeout(10000);
            var countryResponse = System.Text.Json.JsonSerializer.Deserialize<CountryResponse>(json);

            Assert.Multiple(() =>
            {
                Assert.That(countryResponse.Count, Is.EqualTo(1), "Country response count should be 1");
                Assert.That(countryResponse.Data.Id, Is.EqualTo(1), "Country.Id should be 1");
                Assert.That(countryResponse.Data.Name, Is.EqualTo("Ukraine"), "Country.Name should be 'Ukraine'");
                Assert.That(countryResponse.Data.Population, Is.EqualTo(44130000), "Country.Population should be 44130000");
                Assert.That(countryResponse.Data.CapitalId, Is.EqualTo(1), "Country.CapitalId should be 1");
            });
        }
    }
}
