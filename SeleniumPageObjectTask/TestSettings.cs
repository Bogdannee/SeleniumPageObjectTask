using Microsoft.Extensions.Configuration;

namespace SeleniumWebDriverTask
{
    public static class TestSettings
    {
        public static string Browser => Config["Settings:Browser"] ?? "Chrome";
        public static TimeSpan DownloadWait => ReadSeconds("Settings:DownloadWait");

        private static readonly IConfigurationRoot Config = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build(); 

        public static string BaseUrl => Config["Settings:BaseUrl"]
            ?? throw new InvalidOperationException("Settings:BaseUrl is missing in appsettings.json");

        public static TimeSpan ImplicitWait => ReadSeconds("Settings:ImplicitWait");
        public static TimeSpan ExplicitWait => ReadSeconds("Settings:ExplicitWait");

        private static TimeSpan ReadSeconds(string key)
        {
            if (!int.TryParse(Config[key], out var seconds))
                throw new InvalidOperationException($"{key} is missing or not a number in appsettings.json");
            return TimeSpan.FromSeconds(seconds);
        }
    }
}