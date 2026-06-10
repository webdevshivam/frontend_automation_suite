using Microsoft.Playwright;
using UITestAutomation.Configuration;
using UITestAutomation.Infrastructure.Logging;

namespace UITestAutomation.Infrastructure.Helpers;

public static class SessionStorageHelper
{
    public static string GetStorageStatePath()
    {
        var settings = ConfigurationProvider.Current;
        return PathResolver.Resolve(settings.Browser.StorageStatePath);
    }

    public static bool SessionFileExists()
    {
        var path = GetStorageStatePath();
        return File.Exists(path) && new FileInfo(path).Length > 50;
    }

    public static async Task SaveSessionAsync(IBrowserContext context)
    {
        var path = GetStorageStatePath();
        var directory = Path.GetDirectoryName(path);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await context.StorageStateAsync(new BrowserContextStorageStateOptions { Path = path });
        TestLogger.Instance.Information("Login session saved to: {Path}", path);
    }
}
