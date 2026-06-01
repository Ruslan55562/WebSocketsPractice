using System.Text.Json.Serialization;
using WebSocketPractice.Models.Entities;

namespace WebSocketPractice.Models.Responses
{
    public class CapitalResponse
    {
        [JsonPropertyName("count")]
        public int Count { get; set; }

        [JsonPropertyName("data")]
        public Capital Data { get; set; }
    }
}
