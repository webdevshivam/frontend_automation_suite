using Microsoft.Playwright;
using UITestAutomation.Configuration;
using UITestAutomation.Infrastructure.Helpers;

namespace UITestAutomation.Infrastructure.Helpers;

public static class ScreenshotHelper
{
    public static async Task<string?> CaptureAsync(IPage page, string testName, string suffix = "failure")
    {
        var settings = ConfigurationProvider.Current.Recording;
        if (!settings.ScreenshotOnFailure)
        {
            return null;
        }

        var screenshotDir = PathResolver.Resolve(settings.ScreenshotDirectory);
        Directory.CreateDirectory(screenshotDir);

        var safeName = SanitizeFileName(testName);
        var filePath = Path.Combine(
            screenshotDir,
            $"{safeName}_{suffix}_{DateTime.UtcNow:yyyyMMdd_HHmmss}.png");

        await page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = filePath,
            FullPage = false
        });

        return filePath;
    }

    private static string SanitizeFileName(string name) =>
        string.Join("_", name.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
}
