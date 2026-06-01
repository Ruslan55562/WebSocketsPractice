using System.Text.Json.Serialization;

namespace WebSocketPractice.Models.Entities
{
    public class Capital
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("population")]
        public int Population { get; set; }
    }
}
