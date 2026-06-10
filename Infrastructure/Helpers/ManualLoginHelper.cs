using Microsoft.Playwright;
using UITestAutomation.Infrastructure.Logging;

namespace UITestAutomation.Infrastructure.Helpers;

public static class ManualLoginHelper
{
    public static void LogLoginInstructions(int waitMinutes)
    {
        TestLogger.Instance.Warning(">>> LOGIN REQUIRED: Your saved session expired.");
        TestLogger.Instance.Information(">>> A Chrome window will open on the HSA Bank login page.");
        TestLogger.Instance.Information(">>> Enter username, password, and OTP in that window.");
        TestLogger.Instance.Information(">>> Close ALL other Chrome windows if the browser does not appear.");
        TestLogger.Instance.Information(">>> Waiting up to {Minutes} minutes...", waitMinutes);
    }

    public static async Task<bool> WaitForLoginAsync(IPage page, int maxWaitMinutes)
    {
        var deadline = DateTime.UtcNow.AddMinutes(maxWaitMinutes);

        while (DateTime.UtcNow < deadline)
        {
            await Task.Delay(TimeSpan.FromSeconds(2));

            if (!PageNavigationHelper.IsLoginPage(page.Url))
            {
                TestLogger.Instance.Information("Login detected — left auth page.");
                return true;
            }
        }

        return !PageNavigationHelper.IsLoginPage(page.Url);
    }

    public static bool IsSessionExpiredError(Exception ex) =>
        ex.Message.Contains("Redirected to login page", StringComparison.OrdinalIgnoreCase);
}
