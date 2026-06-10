using Microsoft.Extensions.Configuration;

namespace UITestAutomation.Configuration;

public static class ConfigurationProvider
{
    private static readonly Lazy<TestSettings> Settings = new(LoadSettings);

    public static TestSettings Current => Settings.Value;

    private static TestSettings LoadSettings()
    {
        var environment = Environment.GetEnvironmentVariable("TEST_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? "Development";

        var basePath = AppContext.BaseDirectory;

        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("Configuration/appsettings.json", optional: false, reloadOnChange: false)
            .AddJsonFile($"Configuration/appsettings.{environment}.json", optional: true, reloadOnChange: false)
            .AddEnvironmentVariables(prefix: "HSA_")
            .Build();

        var settings = new TestSettings();
        configuration.Bind(settings);
        settings.Environment = environment;
        return settings;
    }
}
