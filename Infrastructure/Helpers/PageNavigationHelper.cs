using Microsoft.Playwright;
using UITestAutomation.Infrastructure.Logging;
using UITestAutomation.Locators;

namespace UITestAutomation.Infrastructure.Helpers;

public static class PageNavigationHelper
{
    public static async Task GotoAsync(IPage page, string url, int timeoutMs = 60000)
    {
        await OnboardingDismissHelper.RegisterAutoDismissHandlersAsync(page);

        await page.GotoAsync(url, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded,
            Timeout = timeoutMs
        });
    }

    public static async Task GotoManageExpensesAsync(IPage page, string manageExpensesUrl, int timeoutMs = 60000)
    {
        await OnboardingDismissHelper.RegisterAutoDismissHandlersAsync(page);
        await GotoAsync(page, manageExpensesUrl, timeoutMs);

        if (IsLoginPage(page.Url))
        {
            throw new InvalidOperationException(
                "Redirected to login page. Session expired or not saved. " +
                "Close Chrome and re-run BrowserSessionSetupTest.Manual_LoginOnce_SaveSessionToProfile.");
        }

        await OnboardingDismissHelper.DismissIfPresentAsync(page, timeoutMs);

        if (OnboardingDismissHelper.IsBlockingManageExpenses(page, manageExpensesUrl))
        {
            TestLogger.Instance.Information(
                "Onboarding or redirect blocked Manage Expenses (URL: {Url}). Retrying navigation.",
                page.Url);

            await OnboardingDismissHelper.DismissIfPresentAsync(page, timeoutMs);
            await GotoAsync(page, manageExpensesUrl, timeoutMs);
            await OnboardingDismissHelper.DismissIfPresentAsync(page, timeoutMs);
        }

        var pageTitle = page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = ManageExpensesLocators.Text.PageTitle,
            Level = 1
        });

        try
        {
            await pageTitle.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = timeoutMs
            });
        }
        catch (TimeoutException)
        {
            TestLogger.Instance.Warning("Manage Expenses title not visible — attempting onboarding dismiss and retry.");
            await OnboardingDismissHelper.DismissIfPresentAsync(page, timeoutMs);

            if (!page.Url.Contains("myExpenses", StringComparison.OrdinalIgnoreCase))
            {
                await GotoAsync(page, manageExpensesUrl, timeoutMs);
                await OnboardingDismissHelper.DismissIfPresentAsync(page, timeoutMs);
            }

            await pageTitle.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = timeoutMs
            });
        }
    }

    public static bool IsLoginPage(string url) =>
        url.Contains("/auth/login", StringComparison.OrdinalIgnoreCase);
}
