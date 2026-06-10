using System.Text.RegularExpressions;
using Microsoft.Playwright;
using UITestAutomation.Core.Base;
using UITestAutomation.Infrastructure.Helpers;
using UITestAutomation.Locators;
using UITestAutomation.Models;
using UITestAutomation.PageObjects.Components;

namespace UITestAutomation.PageObjects.ExpenseManagement;

public sealed class ManageExpensesPage : BasePage
{
    public ManageExpensesPage(IPage page) : base(page)
    {
        ExpenseGrid = new ExpenseGridComponent(page);
        ExpenseCards = new ExpenseCardListComponent(page);
        Filters = new ExpenseFiltersComponent(page);
    }

    public ExpenseGridComponent ExpenseGrid { get; }
    public ExpenseCardListComponent ExpenseCards { get; }
    public ExpenseFiltersComponent Filters { get; }

    public ILocator MainRegion => Page.Locator(ManageExpensesLocators.Roles.MainRegion);
    public ILocator PageTitle => Page.GetByRole(AriaRole.Heading, new PageGetByRoleOptions { Name = ManageExpensesLocators.Text.PageTitle, Level = 1 });
    public ILocator DescriptionText => MainRegion.Locator("span");

    public async Task<string> GetPageDescriptionAsync()
    {
        var count = await DescriptionText.CountAsync();
        var parts = new List<string>();

        for (var i = 0; i < count; i++)
        {
            var text = (await DescriptionText.Nth(i).InnerTextAsync()).Trim();
            if (!string.IsNullOrWhiteSpace(text))
            {
                parts.Add(text);
            }
        }

        return string.Join(" ", parts);
    }

    public async Task<bool> HasExpectedPageContentAsync()
    {
        var description = await GetPageDescriptionAsync();
        var mainText = await MainRegion.InnerTextAsync();

        return mainText.Contains(ManageExpensesLocators.Text.PageDescriptionPrimary, StringComparison.OrdinalIgnoreCase) &&
               (description.Contains(ManageExpensesLocators.Text.PageDescriptionSecondary, StringComparison.OrdinalIgnoreCase) ||
                mainText.Contains(ManageExpensesLocators.Text.PageDescriptionSecondary, StringComparison.OrdinalIgnoreCase));
    }

    public async Task ClickAddExpenseAsync()
    {
        await AddExpenseButton.ScrollIntoViewIfNeededAsync();
        await AddExpenseButton.ClickAsync();
    }

    public async Task ClickUploadReceiptsAsync()
    {
        await UploadReceiptsButton.ScrollIntoViewIfNeededAsync();
        await UploadReceiptsButton.ClickAsync();
    }

    public async Task ClickFiltersAsync() => await Filters.EnsureVisibleAsync();
    public ILocator AvailableBalanceHeading => MainRegion.GetByRole(AriaRole.Heading, new LocatorGetByRoleOptions { Name = ManageExpensesLocators.Text.AvailableBalanceHeading, Level = 3 });
    public ILocator AvailableBalanceValue => MainRegion.Locator("h2").Filter(new LocatorFilterOptions
    {
        HasTextRegex = new Regex(@"\$\d+\.\d{2}")
    });

    public ILocator AddExpenseButton => GetByDataCy(ManageExpensesLocators.BtnAddExpense);
    public ILocator UploadReceiptsButton => GetByDataCy(ManageExpensesLocators.BtnUploadReceipts);
    public ILocator MoreActionsButton => GetByRoleButton(ManageExpensesLocators.Text.MoreActionsButton);
    public ILocator ExportAllExpensesMenuItem => GetByRoleMenuItem(ManageExpensesLocators.Text.ExportAllExpenses);
    public ILocator FiltersButton => GetByRoleButton(ManageExpensesLocators.Text.FiltersButton);

    public ILocator PaginationFirstButton => Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "FIRST" });
    public ILocator PaginationPrevButton => Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "PREV" });
    public ILocator PaginationNextButton => Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "NEXT" });
    public ILocator PaginationLastButton => Page.GetByRole(AriaRole.Button, new PageGetByRoleOptions { Name = "LAST" });
    public ILocator PageNumberInput => Page.Locator($"#{ManageExpensesLocators.PageNumberInputId}");
    public ILocator PageCountLabel => Page.GetByText("OF 1", new PageGetByTextOptions { Exact = false });

    public async Task OpenAsync(string url)
    {
        await PageNavigationHelper.GotoManageExpensesAsync(Page, url);
    }

    public async Task<string> GetAvailableBalanceAsync() =>
        (await AvailableBalanceValue.InnerTextAsync()).Trim();

    public async Task OpenMoreActionsMenuAsync()
    {
        await MoreActionsButton.ClickAsync();
        await ExportAllExpensesMenuItem.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
    }

    public async Task ClickExportAllExpensesAsync()
    {
        await OpenMoreActionsMenuAsync();
        await ExportAllExpensesMenuItem.ClickAsync();
    }

    public async Task<bool> IsLoadedAsync() =>
        await IsVisibleAsync(PageTitle) &&
        await IsVisibleAsync(AddExpenseButton) &&
        await IsVisibleAsync(UploadReceiptsButton) &&
        await HasExpectedPageContentAsync();

    public async Task WaitForExpenseListAsync(int minimumCount = 1, int timeoutMs = 10000)
    {
        var deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
        while (DateTime.UtcNow < deadline)
        {
            if (await ExpenseCards.GetCardCountAsync() >= minimumCount)
            {
                return;
            }

            await Task.Delay(250);
        }
    }

    public async Task EnsurePaginationVisibleAsync()
    {
        await PageNumberInput.ScrollIntoViewIfNeededAsync();
        await PaginationFirstButton.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        });
    }
}
