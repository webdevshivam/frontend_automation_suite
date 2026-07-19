using Microsoft.Playwright;
using UITestAutomation.Configuration;
using UITestAutomation.Core.Base;
using UITestAutomation.Infrastructure.Helpers;
using UITestAutomation.Infrastructure.Logging;

namespace UITestAutomation.Tests.Setup;

public sealed class BrowserSessionSetupTest : BaseTest
{
    [Test]
    public async Task Manual_LoginOnce_SaveSessionToProfile()
    {
        var settings = ConfigurationProvider.Current;

        var sessionPath = SessionStorageHelper.GetStorageStatePath();
        if (File.Exists(sessionPath))
        {
            File.Delete(sessionPath);
            TestLogger.Instance.Information("Removed old session file for fresh login.");
        }

        await SetupBrowserForLoginAsync(nameof(Manual_LoginOnce_SaveSessionToProfile));

        TestLogger.Instance.Information("Session will be saved to: {Path}", sessionPath);
        TestLogger.Instance.Information("Opening login page: {LoginUrl}", settings.Application.LoginUrl);

        await PageNavigationHelper.GotoAsync(
            Page,
            settings.Application.LoginUrl,
            settings.Application.DefaultNavigationTimeoutMs);

        TestLogger.Instance.Information(
            ">>> ACTION REQUIRED: A Chrome window should open on the HSA Bank login page.");
        TestLogger.Instance.Information(
            ">>> Enter username, password, and OTP in that window (not in the terminal).");
        TestLogger.Instance.Information(
            ">>> If you do not see Chrome, close ALL other Chrome windows and run this test again.");

        ManualLoginHelper.LogLoginInstructions(settings.Application.ManualLoginWaitMinutes);

        var loginCompleted = await ManualLoginHelper.WaitForLoginAsync(
            Page,
            settings.Application.ManualLoginWaitMinutes);
        Assert.That(loginCompleted, Is.True,
            $"Login was not completed within {settings.Application.ManualLoginWaitMinutes} minutes.");

        await OnboardingDismissHelper.DismissIfPresentAsync(Page);

        await SessionStorageHelper.SaveSessionAsync(Context);
        Assert.That(SessionStorageHelper.SessionFileExists(), Is.True, "Session file was not created.");

        TestLogger.Instance.Information("Login session file saved. Current URL: {Url}", Page.Url);

        try
        {
            await PageNavigationHelper.GotoManageExpensesAsync(
                Page,
                settings.Application.ManageExpensesUrl,
                settings.Application.DefaultNavigationTimeoutMs);

            Assert.That(Page.Url, Does.Contain("myExpenses").IgnoreCase);
            TestLogger.Instance.Information("Manage Expenses verified. Setup complete.");
        }
        catch (Exception ex)
        {
            TestLogger.Instance.Warning(
                ex,
                "Manage Expenses navigation failed, but session file was saved. Other tests may still work.");
        }

        await SessionStorageHelper.SaveSessionAsync(Context);

        TestLogger.Instance.Information(
            "DONE — Run SavedSession_OpensManageExpensesDirectly to verify, then run all other tests.");
    }
}
