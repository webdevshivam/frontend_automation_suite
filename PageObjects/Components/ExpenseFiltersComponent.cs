using Microsoft.Playwright;
using UITestAutomation.Core.Base;
using UITestAutomation.Locators;

namespace UITestAutomation.PageObjects.Components;

public sealed class ExpenseFiltersComponent : BasePage
{
    private const int ActionTimeoutMs = 3000;

    public ExpenseFiltersComponent(IPage page) : base(page) { }

    private ILocator MainRegion => Page.Locator(ManageExpensesLocators.Roles.MainRegion);

    private ILocator FiltersRow => MainRegion
        .Locator(".text-search")
        .Locator("xpath=ancestor::div[contains(@class,'col')][1]");

    public ILocator ShowFiltersButton => MainRegion.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
    {
        Name = ManageExpensesLocators.Text.FiltersButton,
        Exact = true
    });

    public ILocator HideFiltersButton => MainRegion.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions
    {
        Name = ManageExpensesLocators.Text.HideFiltersButton,
        Exact = true
    });

    public ILocator CategoryDropdownToggle => FiltersRow.Locator("button.dropdown-toggle").Nth(0);

    public ILocator DateRangeDropdownToggle => FiltersRow.Locator("button.dropdown-toggle").Nth(1);

    public ILocator SearchInput => MainRegion.GetByPlaceholder(ManageExpensesLocators.Text.SearchPlaceholder);

    public ILocator SortOrderDropdownToggle => MainRegion.Locator("button.dropdown-toggle").Filter(new LocatorFilterOptions
    {
        HasTextRegex = new System.Text.RegularExpressions.Regex("Sort Order:", System.Text.RegularExpressions.RegexOptions.IgnoreCase)
    });

    public async Task EnsureVisibleAsync()
    {
        if (await HideFiltersButton.IsVisibleAsync())
        {
            return;
        }

        await ShowFiltersButton.ClickAsync(new LocatorClickOptions { Timeout = ActionTimeoutMs });
        await HideFiltersButton.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = ActionTimeoutMs
        });
    }

    public async Task HideAsync()
    {
        if (!await HideFiltersButton.IsVisibleAsync())
        {
            return;
        }

        await HideFiltersButton.ClickAsync(new LocatorClickOptions { Timeout = ActionTimeoutMs });
    }

    public async Task DismissAsync()
    {
        await Page.Keyboard.PressAsync("Escape");
        await HideAsync();
    }

    public async Task ClearAllFiltersAsync()
    {
        try
        {
            await EnsureVisibleAsync();
            await SelectCategoryAsync(ManageExpensesLocators.FilterCategories.All);
            await SelectDateRangeAsync(ManageExpensesLocators.FilterDateRanges.All);
            await ClearSearchAsync();
            await HideAsync();
        }
        catch (PlaywrightException)
        {
            await DismissAsync();
        }
    }

    public async Task SelectCategoryAsync(string category)
    {
        await EnsureVisibleAsync();
        await SelectDropdownOptionAsync(CategoryDropdownToggle, category);
    }

    public async Task SelectDateRangeAsync(string dateRange)
    {
        await EnsureVisibleAsync();
        await SelectDropdownOptionAsync(DateRangeDropdownToggle, dateRange);
    }

    public async Task SearchAsync(string searchText)
    {
        await EnsureVisibleAsync();
        await SearchInput.FillAsync(searchText);
    }

    public async Task ClearSearchAsync()
    {
        await EnsureVisibleAsync();
        await SearchInput.FillAsync(string.Empty);
    }

    public async Task SelectMobileSortOrderAsync(string sortOption)
    {
        await EnsureVisibleAsync();
        await SelectDropdownOptionAsync(SortOrderDropdownToggle, sortOption);
    }

    public async Task<bool> AreFilterControlsVisibleAsync()
    {
        await EnsureVisibleAsync();

        return await CategoryDropdownToggle.IsVisibleAsync() &&
               await DateRangeDropdownToggle.IsVisibleAsync() &&
               await SearchInput.IsVisibleAsync();
    }

    public Task ResetAsync() => ClearAllFiltersAsync();

    public static bool IsCategoryReset(string buttonText) =>
        buttonText.Contains(ManageExpensesLocators.Text.SelectCategoryButton, StringComparison.OrdinalIgnoreCase) ||
        buttonText.Contains(ManageExpensesLocators.FilterCategories.All, StringComparison.OrdinalIgnoreCase);

    public static bool IsDateRangeApplied(string buttonText, string expectedRange)
    {
        if (expectedRange.Equals(ManageExpensesLocators.FilterDateRanges.Last12Months, StringComparison.OrdinalIgnoreCase))
        {
            return buttonText.Contains("last12", StringComparison.OrdinalIgnoreCase) ||
                   buttonText.Contains("Last 12 months", StringComparison.OrdinalIgnoreCase);
        }

        return buttonText.Contains(expectedRange, StringComparison.OrdinalIgnoreCase);
    }

    private async Task SelectDropdownOptionAsync(ILocator toggle, string optionName)
    {
        await toggle.ScrollIntoViewIfNeededAsync();

        var dropdown = toggle.Locator("xpath=ancestor::*[contains(@class,'dropdown')][1]");
        await toggle.ClickAsync(new LocatorClickOptions { Timeout = ActionTimeoutMs, Force = true });

        var menu = dropdown.Locator(".dropdown-menu");
        await WaitForDropdownMenuAsync(toggle, menu);

        await menu.Locator(".dropdown-item").Filter(new LocatorFilterOptions
        {
            HasText = optionName
        }).First.ClickAsync(new LocatorClickOptions { Timeout = ActionTimeoutMs, Force = true });

        await Page.Keyboard.PressAsync("Escape");
    }

    private async Task WaitForDropdownMenuAsync(ILocator toggle, ILocator menu)
    {
        try
        {
            await menu.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = ActionTimeoutMs
            });
        }
        catch (TimeoutException)
        {
            await Page.Keyboard.PressAsync("Escape");
            await Task.Delay(150);
            await toggle.ClickAsync(new LocatorClickOptions { Force = true, Timeout = ActionTimeoutMs });
            await menu.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = ActionTimeoutMs
            });
        }
    }
}
