using Microsoft.Playwright;

namespace UITestAutomation.Infrastructure.Helpers;

public static class WaitHelper
{
    public static async Task WaitForPageReadyAsync(IPage page, int timeoutMs = 30000)
    {
        await page.WaitForLoadStateAsync(LoadState.DOMContentLoaded, new PageWaitForLoadStateOptions
        {
            Timeout = timeoutMs
        });
    }

    public static async Task WaitForModalVisibleAsync(ILocator modal, int timeoutMs = 15000)
    {
        await modal.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = timeoutMs
        });
    }
}
