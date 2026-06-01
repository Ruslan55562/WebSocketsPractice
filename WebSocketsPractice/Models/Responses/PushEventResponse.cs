using System.Text.Json.Serialization;

namespace WebSocketPractice.Models.Responses
{
    public class PushEvent
    {
        [JsonPropertyName("count")]
        public int Count { get; set; }

        [JsonPropertyName("data")]
        public string Data { get; set; }
    }
}
