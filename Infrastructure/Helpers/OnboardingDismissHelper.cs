using Microsoft.Playwright;
using UITestAutomation.Infrastructure.Logging;
using UITestAutomation.Locators;

namespace UITestAutomation.Infrastructure.Helpers;

/// <summary>
/// Dismisses HSA Bank onboarding / personal-details popups that block Manage Expenses.
/// Uses Playwright locator handlers plus proactive checks after navigation.
/// </summary>
public static class OnboardingDismissHelper
{
    private const int DismissTimeoutMs = 5000;
    private static readonly HashSet<IPage> RegisteredPages = [];

    public static async Task RegisterAutoDismissHandlersAsync(IPage page)
    {
        if (RegisteredPages.Contains(page))
        {
            return;
        }

        RegisteredPages.Add(page);

        page.Close += (_, _) => RegisteredPages.Remove(page);

        foreach (var hint in OnboardingLocators.ScreenTextHints)
        {
            var trigger = page.GetByText(hint, new PageGetByTextOptions { Exact = false });
            await page.AddLocatorHandlerAsync(
                trigger,
                async _ => await ClickBestDismissButtonAsync(page),
                new PageAddLocatorHandlerOptions { NoWaitAfter = true });
        }
    }

    public static async Task DismissIfPresentAsync(IPage page, int timeoutMs = DismissTimeoutMs)
    {
        if (page.IsClosed)
        {
            return;
        }

        await DismissOnboardingDialogsAsync(page, timeoutMs);

        foreach (var hint in OnboardingLocators.ScreenTextHints)
        {
            var marker = page.GetByText(hint, new PageGetByTextOptions { Exact = false });
            if (!await marker.IsVisibleAsync())
            {
                continue;
            }

            TestLogger.Instance.Information("Onboarding screen detected: {Hint}", hint);
            await ClickBestDismissButtonAsync(page);
            await Task.Delay(300);
        }

        await RemoveOrphanBackdropsAsync(page);
    }

    public static bool IsOnboardingUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            return false;
        }

        return OnboardingLocators.OnboardingUrlFragments.Any(fragment =>
            url.Contains(fragment, StringComparison.OrdinalIgnoreCase));
    }

    public static bool IsBlockingManageExpenses(IPage page, string manageExpensesUrl)
    {
        if (PageNavigationHelper.IsLoginPage(page.Url))
        {
            return true;
        }

        if (IsOnboardingUrl(page.Url))
        {
            return true;
        }

        return !page.Url.Contains("myExpenses", StringComparison.OrdinalIgnoreCase) &&
               manageExpensesUrl.Contains("myExpenses", StringComparison.OrdinalIgnoreCase);
    }

    private static async Task DismissOnboardingDialogsAsync(IPage page, int timeoutMs)
    {
        var dialogs = page.Locator("[role='dialog'], .modal.show, .modal-dialog");
        var count = await dialogs.CountAsync();

        for (var i = 0; i < count; i++)
        {
            var dialog = dialogs.Nth(i);
            if (!await dialog.IsVisibleAsync())
            {
                continue;
            }

            if (await IsKnownExpenseModalAsync(dialog))
            {
                continue;
            }

            var dialogText = await SafeInnerTextAsync(dialog);
            if (!LooksLikeOnboarding(dialogText))
            {
                continue;
            }

            TestLogger.Instance.Information("Closing onboarding dialog.");
            await ClickDismissInContainerAsync(page, dialog, timeoutMs);
        }
    }

    private static async Task ClickBestDismissButtonAsync(IPage page)
    {
        if (await ClickDismissInContainerAsync(page, page.Locator("body")))
        {
            return;
        }

        await page.Keyboard.PressAsync("Escape");
    }

    private static async Task<bool> ClickDismissInContainerAsync(
        IPage page,
        ILocator container,
        int timeoutMs = DismissTimeoutMs)
    {
        foreach (var label in OnboardingLocators.DismissButtonLabels)
        {
            var button = container.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
            {
                Name = label,
                Exact = false
            });

            if (await button.IsVisibleAsync())
            {
                TestLogger.Instance.Information("Dismissing onboarding via button: {Label}", label);
                await button.ClickAsync(new LocatorClickOptions { Timeout = timeoutMs });
                return true;
            }

            var link = container.GetByRole(AriaRole.Link, new LocatorGetByRoleOptions
            {
                Name = label,
                Exact = false
            });

            if (await link.IsVisibleAsync())
            {
                TestLogger.Instance.Information("Dismissing onboarding via link: {Label}", label);
                await link.ClickAsync(new LocatorClickOptions { Timeout = timeoutMs });
                return true;
            }
        }

        var closeButton = container.Locator(
            "button.close[aria-label='Close'], button[aria-label='Close'], .modal-header button.close").First;

        if (await closeButton.IsVisibleAsync())
        {
            TestLogger.Instance.Information("Dismissing onboarding via close icon.");
            await closeButton.ClickAsync(new LocatorClickOptions { Timeout = timeoutMs });
            return true;
        }

        return false;
    }

    private static async Task<bool> IsKnownExpenseModalAsync(ILocator dialog)
    {
        var id = await dialog.GetAttributeAsync("id") ?? string.Empty;
        return OnboardingLocators.KnownExpenseModalIds.Any(known =>
            id.Contains(known, StringComparison.OrdinalIgnoreCase));
    }

    private static bool LooksLikeOnboarding(string text) =>
        OnboardingLocators.ScreenTextHints.Any(hint =>
            text.Contains(hint, StringComparison.OrdinalIgnoreCase));

    private static async Task<string> SafeInnerTextAsync(ILocator locator)
    {
        try
        {
            return await locator.InnerTextAsync();
        }
        catch (PlaywrightException)
        {
            return string.Empty;
        }
    }

    private static async Task RemoveOrphanBackdropsAsync(IPage page)
    {
        var manageExpensesTitle = page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions
        {
            Name = ManageExpensesLocators.Text.PageTitle,
            Level = 1
        });

        if (!await manageExpensesTitle.IsVisibleAsync())
        {
            return;
        }

        var backdrop = page.Locator(".modal-backdrop.show");
        if (await backdrop.CountAsync() == 0)
        {
            return;
        }

        TestLogger.Instance.Information("Removing leftover modal backdrop after onboarding dismiss.");
        await page.Keyboard.PressAsync("Escape");
    }
}
