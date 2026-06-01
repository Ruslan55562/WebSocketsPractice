using Microsoft.Extensions.Configuration;

namespace WebSocketPractice.Configuration;

public static class TestSettings
{
    private static readonly IConfigurationRoot Configuration;

    static TestSettings()
    {
        Configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();
    }

    public static string BaseUrl =>
        Configuration["WebSocketSettings:BaseUrl"];

}
