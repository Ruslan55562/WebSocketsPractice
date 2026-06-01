using System.Text.Json.Serialization;
using WebSocketPractice.Models.Entities;

namespace WebSocketPractice.Models.Responses
{
    public class CountryResponse
    {
        [JsonPropertyName("count")]
        public int Count { get; set; }

        [JsonPropertyName("data")]
        public Country Data { get; set; }
    }
}
