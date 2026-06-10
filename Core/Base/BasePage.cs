using Microsoft.Playwright;
using UITestAutomation.Infrastructure.Helpers;

namespace UITestAutomation.Core.Base;

public abstract class BasePage
{
    protected BasePage(IPage page) => Page = page;

    protected IPage Page { get; }

    protected ILocator GetByDataCy(string value) => Page.Locator($"[data-cy='{value}']");

    protected ILocator GetByRoleButton(string name, bool exact = false) =>
        Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = name, Exact = exact });

    protected ILocator GetByRoleLink(string name, bool exact = false) =>
        Page.GetByRole(AriaRole.Link, new PageGetByRoleOptions { Name = name, Exact = exact });

    protected ILocator GetByRoleMenuItem(string name) =>
        Page.GetByRole(AriaRole.Menuitem, new PageGetByRoleOptions { Name = name });

    protected async Task NavigateToAsync(string url)
    {
        await PageNavigationHelper.GotoAsync(Page, url);
    }

    protected async Task<bool> IsVisibleAsync(ILocator locator, int timeoutMs = 5000)
    {
       try
        {
            await locator.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = timeoutMs
            });
            return true;
        }
        catch (TimeoutException)
        {
            return false;
        }
    }
}
