using Microsoft.Playwright;
using UITestAutomation.Core.Base;
using UITestAutomation.Locators;

namespace UITestAutomation.PageObjects.Components;

public sealed class ExpenseGridComponent : BasePage
{
    public ExpenseGridComponent(IPage page) : base(page) { }

    public ILocator GridHeaderContainer => Page.Locator(ManageExpensesLocators.ExpenseGridHeaderContainer);
    public ILocator ColumnHeaders => Page.Locator(ManageExpensesLocators.ExpenseColumnHeader);

    public ILocator SourceColumnHeader => ColumnHeaders.Filter(new LocatorFilterOptions { HasText = ManageExpensesLocators.GridColumns.Source });
    public ILocator AmountColumnHeader => ColumnHeaders.Filter(new LocatorFilterOptions { HasText = ManageExpensesLocators.GridColumns.Amount });
    public ILocator DateColumnHeader => ColumnHeaders.Filter(new LocatorFilterOptions { HasText = ManageExpensesLocators.GridColumns.DateOfExpense });
    public ILocator MerchantColumnHeader => ColumnHeaders.Filter(new LocatorFilterOptions { HasText = ManageExpensesLocators.GridColumns.MerchantProvider });
    public ILocator PlanColumnHeader => ColumnHeaders.Filter(new LocatorFilterOptions { HasText = ManageExpensesLocators.GridColumns.PlanName });
    public ILocator StatusColumnHeader => ColumnHeaders.Filter(new LocatorFilterOptions { HasText = ManageExpensesLocators.GridColumns.Status });

    public async Task<IReadOnlyList<string>> GetVisibleColumnNamesAsync()
    {
        var headers = ColumnHeaders.Locator("small");
        var count = await headers.CountAsync();
        var names = new List<string>();

        for (var i = 0; i < count; i++)
        {
            names.Add((await headers.Nth(i).InnerTextAsync()).Trim());
        }

        return names;
    }

    public async Task<bool> AreAllExpectedColumnsVisibleAsync()
    {
        var expected = new[]
        {
            ManageExpensesLocators.GridColumns.Source,
            ManageExpensesLocators.GridColumns.Amount,
            ManageExpensesLocators.GridColumns.DateOfExpense,
            ManageExpensesLocators.GridColumns.MerchantProvider,
            ManageExpensesLocators.GridColumns.PlanName,
            ManageExpensesLocators.GridColumns.Status
        };

        var visible = await GetVisibleColumnNamesAsync();
        return expected.All(column => visible.Any(v => v.Contains(column, StringComparison.OrdinalIgnoreCase)));
    }

    public ILocator ExpenseRows => Page.Locator(ManageExpensesLocators.ExpenseCardItem);

    public async Task OpenFirstRowAsync()
    {
        var row = ExpenseRows.First;
        await row.ScrollIntoViewIfNeededAsync();
        await row.ClickAsync();
    }

    public async Task<int> GetRowCountAsync() => await ExpenseRows.CountAsync();

    public async Task ClickSortByAmountAsync() => await AmountColumnHeader.ClickAsync();
    public async Task ClickSortByDateAsync() => await DateColumnHeader.ClickAsync();
    public async Task ClickSortByMerchantAsync() => await MerchantColumnHeader.ClickAsync();
    public async Task ClickSortByPlanAsync() => await PlanColumnHeader.ClickAsync();
    public async Task ClickSortByStatusAsync() => await StatusColumnHeader.ClickAsync();
}
