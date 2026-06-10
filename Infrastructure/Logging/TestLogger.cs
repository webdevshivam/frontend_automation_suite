using Serilog;
using Serilog.Events;
using UITestAutomation.Configuration;

namespace UITestAutomation.Infrastructure.Logging;

public static class TestLogger
{
    private static ILogger? _logger;

    public static ILogger Instance
    {
        get
        {
            if (_logger is not null)
            {
                return _logger;
            }

            var settings = ConfigurationProvider.Current.Reporting;
            Directory.CreateDirectory(settings.LogDirectory);

            _logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console(restrictedToMinimumLevel: LogEventLevel.Information)
                .WriteTo.File(
                    Path.Combine(settings.LogDirectory, "test-run-.log"),
                    rollingInterval: RollingInterval.Day,
                    restrictedToMinimumLevel: LogEventLevel.Debug)
                .CreateLogger();

            return _logger;
        }
    }

    public static void Reset() => _logger = null;
}
