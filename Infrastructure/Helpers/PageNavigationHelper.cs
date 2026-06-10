using Microsoft.Playwright;
using UITestAutomation.Locators;

namespace UITestAutomation.Infrastructure.Helpers;

public static class PageNavigationHelper
{
    public static async Task GotoAsync(IPage page, string url, int timeoutMs = 60000)
    {
        await page.GotoAsync(url, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded,
            Timeout = timeoutMs
        });
    }

    public static async Task GotoManageExpensesAsync(IPage page, string manageExpensesUrl, int timeoutMs = 60000)
    {
        await GotoAsync(page, manageExpensesUrl, timeoutMs);

        if (IsLoginPage(page.Url))
        {
            throw new InvalidOperationException(
                "Redirected to login page. Session expired or not saved. " +
                "Close Chrome and re-run BrowserSessionSetupTest.Manual_LoginOnce_SaveSessionToProfile.");
        }

        var pageTitle = page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = ManageExpensesLocators.Text.PageTitle,
            Level = 1
        });

        await pageTitle.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = timeoutMs
        });
    }

    public static bool IsLoginPage(string url) =>
        url.Contains("/auth/login", StringComparison.OrdinalIgnoreCase);
}
