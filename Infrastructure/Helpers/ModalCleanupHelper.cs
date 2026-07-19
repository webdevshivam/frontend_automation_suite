using Microsoft.Playwright;
using UITestAutomation.Configuration;
using UITestAutomation.Infrastructure.Logging;
using UITestAutomation.Locators;
using UITestAutomation.PageObjects.Components;

namespace UITestAutomation.Infrastructure.Helpers;

public static class ModalCleanupHelper
{
    private const int CleanupTimeoutMs = 3000;

    public static async Task CloseAllAsync(IPage page, int timeoutMs = CleanupTimeoutMs)
    {
        if (page.IsClosed)
        {
            return;
        }

        await CloseOpenDropdownsAsync(page);
        await DismissOnboardingAsync(page, timeoutMs);
        await CloseDebitCardModalAsync(page, timeoutMs);
        await CloseExpenseEditModalAsync(page, timeoutMs);
        await CloseUploadReceiptModalAsync(page, timeoutMs);
        await DismissFilterPanelAsync(page);
        await RemoveModalBackdropsAsync(page);
    }

    public static async Task CleanupPageStateAsync(IPage page)
    {
        if (page.IsClosed)
        {
            return;
        }

        await CloseAllAsync(page);
        await ClearAllFiltersAsync(page);
    }

    public static async Task EnsureManageExpensesReadyAsync(IPage page, int timeoutMs = 30000)
    {
        if (page.IsClosed)
        {
            throw new PlaywrightException("Browser page is closed. Cannot reset to Manage Expenses.");
        }

        var settings = ConfigurationProvider.Current;

        await CloseAllAsync(page, CleanupTimeoutMs);

        await OnboardingDismissHelper.DismissIfPresentAsync(page, CleanupTimeoutMs);

        if (PageNavigationHelper.IsLoginPage(page.Url) ||
            !page.Url.Contains("myExpenses", StringComparison.OrdinalIgnoreCase))
        {
            await PageNavigationHelper.GotoManageExpensesAsync(
                page,
                settings.Application.ManageExpensesUrl,
                timeoutMs);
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

        await OnboardingDismissHelper.DismissIfPresentAsync(page, CleanupTimeoutMs);

        await page.SetViewportSizeAsync(
            settings.Browser.ViewportWidth,
            settings.Browser.ViewportHeight);

        await ClearAllFiltersAsync(page);
    }

    private static async Task DismissOnboardingAsync(IPage page, int timeoutMs)
    {
        try
        {
            await OnboardingDismissHelper.DismissIfPresentAsync(page, timeoutMs);
        }
        catch (Exception ex)
        {
            TestLogger.Instance.Warning(ex, "Onboarding dismiss skipped.");
        }
    }

    private static async Task CloseDebitCardModalAsync(IPage page, int timeoutMs)
    {
        var modal = page.Locator("[id*='debitCardTransaction-modal']").First;
        if (!await modal.IsVisibleAsync())
        {
            return;
        }

        TestLogger.Instance.Information("Closing debit card transaction modal.");

        var closeHeader = modal.Locator("button.close[aria-label='Close']");
        if (await closeHeader.IsVisibleAsync())
        {
            await closeHeader.ClickAsync(new LocatorClickOptions { Force = true, Timeout = timeoutMs });
        }
        else
        {
            await page.Keyboard.PressAsync("Escape");
        }

        try
        {
            await modal.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Hidden,
                Timeout = timeoutMs
            });
        }
        catch (TimeoutException)
        {
            await page.Keyboard.PressAsync("Escape");
        }
    }

    private static async Task CloseExpenseEditModalAsync(IPage page, int timeoutMs)
    {
        var modal = page.Locator($"#{ManageExpensesLocators.ExpenseEditModalId}");
        if (!await modal.IsVisibleAsync())
        {
            return;
        }

        TestLogger.Instance.Information("Closing expense edit modal.");

        var cancel = modal.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
        {
            Name = ManageExpensesLocators.Text.CancelButton,
            Exact = true
        });

        if (await cancel.IsVisibleAsync())
        {
            await cancel.ClickAsync(new LocatorClickOptions { Force = true, Timeout = timeoutMs });
        }
        else
        {
            var closeFooter = modal.Locator("button.btn").Filter(new LocatorFilterOptions
            {
                HasText = ManageExpensesLocators.Text.CloseButton
            });

            if (await closeFooter.IsVisibleAsync())
            {
                try
                {
                    await closeFooter.ClickAsync(new LocatorClickOptions { Force = true, Timeout = timeoutMs });
                }
                catch (PlaywrightException)
                {
                    await modal.Page.Keyboard.PressAsync("Escape");
                }
            }
            else
            {
                await modal.Page.Keyboard.PressAsync("Escape");
            }
        }

        await WaitForModalHiddenAsync(modal, timeoutMs);
    }

    private static async Task CloseUploadReceiptModalAsync(IPage page, int timeoutMs)
    {
        var modal = page.Locator($"#{ManageExpensesLocators.UploadReceiptModalId}");
        if (!await modal.IsVisibleAsync())
        {
            return;
        }

        TestLogger.Instance.Information("Closing upload receipt modal.");

        var closeFooter = modal.Locator("button.expense-form-btn").Filter(new LocatorFilterOptions
        {
            HasText = ManageExpensesLocators.Text.CloseButton
        });

        if (await closeFooter.IsVisibleAsync())
        {
            await closeFooter.ClickAsync(new LocatorClickOptions { Force = true, Timeout = timeoutMs });
        }
        else
        {
            var closeHeader = modal.Locator("button.close[aria-label='Close']");
            if (await closeHeader.IsVisibleAsync())
            {
                await closeHeader.ClickAsync(new LocatorClickOptions { Force = true, Timeout = timeoutMs });
            }
        }

        await WaitForModalHiddenAsync(modal, timeoutMs);
    }

    private static async Task DismissFilterPanelAsync(IPage page)
    {
        try
        {
            var filters = new ExpenseFiltersComponent(page);
            await filters.DismissAsync();
        }
        catch (Exception ex)
        {
            TestLogger.Instance.Warning(ex, "Filter panel dismiss skipped.");
        }
    }

    private static async Task ClearAllFiltersAsync(IPage page)
    {
        try
        {
            var filters = new ExpenseFiltersComponent(page);
            await filters.ClearAllFiltersAsync();
        }
        catch (Exception ex)
        {
            TestLogger.Instance.Warning(ex, "Filter clear skipped.");
        }
    }

    private static async Task CloseOpenDropdownsAsync(IPage page)
    {
        if (page.IsClosed)
        {
            return;
        }

        try
        {
            await page.Keyboard.PressAsync("Escape");

            var openMenus = page.Locator(".dropdown-menu.show");
            if (await openMenus.CountAsync() == 0)
            {
                return;
            }

            await page.Keyboard.PressAsync("Escape");
        }
        catch (PlaywrightException ex) when (ex.Message.Contains("closed", StringComparison.OrdinalIgnoreCase))
        {
            TestLogger.Instance.Warning("Skipped dropdown cleanup because the browser was closed.");
        }
    }

    private static async Task RemoveModalBackdropsAsync(IPage page)
    {
        if (page.IsClosed)
        {
            return;
        }

        try
        {
            var backdrop = page.Locator(".modal-backdrop.show");
            if (await backdrop.CountAsync() == 0)
            {
                return;
            }

            await page.Keyboard.PressAsync("Escape");
        }
        catch (PlaywrightException ex) when (ex.Message.Contains("closed", StringComparison.OrdinalIgnoreCase))
        {
            TestLogger.Instance.Warning("Skipped backdrop cleanup because the browser was closed.");
        }
    }

    private static async Task WaitForModalHiddenAsync(ILocator modal, int timeoutMs)
    {
        try
        {
            await modal.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Hidden,
                Timeout = timeoutMs
            });
        }
        catch (TimeoutException)
        {
            TestLogger.Instance.Warning("Modal did not hide in time; sending Escape.");
            await modal.Page.Keyboard.PressAsync("Escape");
        }
    }
}
