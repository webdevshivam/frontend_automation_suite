using Microsoft.Playwright;
using UITestAutomation.Core.Base;
using UITestAutomation.Locators;

namespace UITestAutomation.PageObjects.Navigation;

public sealed class NavigationMenuPage : BasePage
{
    public NavigationMenuPage(IPage page) : base(page) { }

    public ILocator ManageExpensesLink => GetByDataCy(ManageExpensesLocators.NavManageExpenses);

    public async Task NavigateToManageExpensesAsync()
    {
        await ManageExpensesLink.ClickAsync();
        await Page.WaitForURLAsync("**/#/expense-management/myExpenses**");
    }

    public async Task<bool> IsManageExpensesLinkActiveAsync()
    {
        var ariaCurrent = await ManageExpensesLink.GetAttributeAsync("aria-current");
        return ariaCurrent == "page";
    }
}
