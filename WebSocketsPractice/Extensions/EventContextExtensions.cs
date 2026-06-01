using Newtonsoft.Json.Linq;
using SocketIOClient;

namespace WebSocketPractice.Extensions;

public static class EventContextExtensions
{
    public static string ExtractData(this IEventContext context)
    {
        try
        {
            var element = context.GetValue<System.Text.Json.JsonElement>(0);
            var raw = element.GetRawText();
            var obj = JObject.Parse(raw);
            return obj["data"]?.ToString() ?? raw;
        }
        catch
        {
            return context.GetValue<string>(0);
        }
    }
}
