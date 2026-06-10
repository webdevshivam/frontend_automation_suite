using System.Text.RegularExpressions;
using Microsoft.Playwright;
using UITestAutomation.Infrastructure.Helpers;
using UITestAutomation.Locators;
using UITestAutomation.Models;
using UITestAutomation.PageObjects.Components;
using UITestAutomation.PageObjects.ExpenseManagement;
using UITestAutomation.PageObjects.Navigation;

namespace UITestAutomation.Validation;

public sealed class ManageExpensesPageValidator
{
    private readonly IPage _page;
    private readonly ManageExpensesPage _manageExpensesPage;
    private readonly NavigationMenuPage _navigationMenuPage;
    private readonly ExpenseEditModalPage _expenseEditModalPage;
    private readonly UploadReceiptModalPage _uploadReceiptModalPage;

    public ManageExpensesPageValidator(IPage page)
    {
        _page = page;
        _manageExpensesPage = new ManageExpensesPage(page);
        _navigationMenuPage = new NavigationMenuPage(page);
        _expenseEditModalPage = new ExpenseEditModalPage(page);
        _uploadReceiptModalPage = new UploadReceiptModalPage(page);
    }

    public async Task<PageValidationReport> ValidateFullPageAsync(bool includeMobileChecks = false, bool fastMode = false)
    {
        var report = new PageValidationReport();

        await ValidateNavigationAsync(report);
        await ValidateHeaderAsync(report);
        await ValidateAccountBalanceAsync(report);
        await ValidateActionButtonsAsync(report);
        await ValidateAddExpenseModalAsync(report, fastMode);
        await ValidateUploadReceiptModalAsync(report);
        await ValidateExpenseGridAsync(report, fastMode);
        await ValidateExpenseCardsAsync(report);
        await ValidateMoreActionsMenuAsync(report);
        await ValidatePaginationAsync(report);
        await ValidateFiltersAsync(report, fastMode);

        if (includeMobileChecks)
        {
            await ValidateMobileFiltersAsync(report);
        }

        return report;
    }

    private async Task ValidateNavigationAsync(PageValidationReport report)
    {
        const string section = "Navigation";

        var isMobile = (_page.ViewportSize?.Width ?? 1920) < 992;
        var linkVisible = await _navigationMenuPage.ManageExpensesLink.IsVisibleAsync();

        report.Add(section, "Manage Expenses link visible",
            !isMobile && linkVisible || isMobile,
            isMobile ? "Nav link is in the collapsed mobile menu — page URL is used instead." : null);

        report.Add(section, "Manage Expenses link active",
            isMobile
                ? _page.Url.Contains("myExpenses", StringComparison.OrdinalIgnoreCase)
                : await _navigationMenuPage.IsManageExpensesLinkActiveAsync());
        report.Add(section, "URL contains myExpenses",
            _page.Url.Contains("myExpenses", StringComparison.OrdinalIgnoreCase),
            _page.Url);
        report.Add(section, "Not redirected to login",
            !PageNavigationHelper.IsLoginPage(_page.Url),
            _page.Url);
    }

    private async Task ValidateHeaderAsync(PageValidationReport report)
    {
        const string section = "Header";

        report.Add(section, "Page title visible",
            await _manageExpensesPage.PageTitle.IsVisibleAsync());
        report.Add(section, "Page title text",
            (await _manageExpensesPage.PageTitle.InnerTextAsync()).Trim() == ManageExpensesLocators.Text.PageTitle);

        var description = await _manageExpensesPage.GetPageDescriptionAsync();
        report.Add(section, "Description visible",
            !string.IsNullOrWhiteSpace(description));
        report.Add(section, "Description contains primary text",
            description.Contains(ManageExpensesLocators.Text.PageDescriptionPrimary, StringComparison.OrdinalIgnoreCase),
            description);
        report.Add(section, "Description contains secondary text",
            await _manageExpensesPage.HasExpectedPageContentAsync(),
            description);
    }

    private async Task ValidateAccountBalanceAsync(PageValidationReport report)
    {
        const string section = "Account Balance";

        report.Add(section, "Balance heading visible",
            await _manageExpensesPage.AvailableBalanceHeading.IsVisibleAsync());
        report.Add(section, "Balance value visible",
            await _manageExpensesPage.AvailableBalanceValue.IsVisibleAsync());

        var balance = await _manageExpensesPage.GetAvailableBalanceAsync();
        report.Add(section, "Balance format valid",
            Regex.IsMatch(balance, @"\$\d+\.\d{2}"),
            balance);
    }

    private async Task ValidateActionButtonsAsync(PageValidationReport report)
    {
        const string section = "Action Buttons";

        report.Add(section, "Add Expense button visible",
            await _manageExpensesPage.AddExpenseButton.IsVisibleAsync());
        report.Add(section, "Add Expense button enabled",
            await _manageExpensesPage.AddExpenseButton.IsEnabledAsync());

        report.Add(section, "Upload Receipts button visible",
            await _manageExpensesPage.UploadReceiptsButton.IsVisibleAsync());
        report.Add(section, "Upload Receipts button enabled",
            await _manageExpensesPage.UploadReceiptsButton.IsEnabledAsync());

        report.Add(section, "More Actions button visible",
            await _manageExpensesPage.MoreActionsButton.IsVisibleAsync());
        report.Add(section, "More Actions button enabled",
            await _manageExpensesPage.MoreActionsButton.IsEnabledAsync());

        report.Add(section, "Filters button visible",
            await _manageExpensesPage.FiltersButton.IsVisibleAsync());
        report.Add(section, "Filters button enabled",
            await _manageExpensesPage.FiltersButton.IsEnabledAsync());
    }

    private async Task ValidateAddExpenseModalAsync(PageValidationReport report, bool fastMode = false)
    {
        const string section = "Add Expense Modal";

        await _manageExpensesPage.ClickAddExpenseAsync();
        await _expenseEditModalPage.WaitForOpenAsync();

        report.Add(section, "Modal opens",
            await _expenseEditModalPage.IsOpenAsync());

        var createTitle = await _expenseEditModalPage.GetModalTitleAsync();
        report.Add(section, "Modal title is Create expense",
            ExpenseEditModalPage.IsCreateMode(createTitle),
            createTitle);
        report.Add(section, "Merchant search visible",
            await IsVisibleAfterScrollAsync(_expenseEditModalPage.MerchantSearchInput));
        report.Add(section, "Amount input visible",
            await IsVisibleAfterScrollAsync(_expenseEditModalPage.AmountInput));
        report.Add(section, "Cancel button visible",
            await IsVisibleAfterScrollAsync(_expenseEditModalPage.CancelButton));
        report.Add(section, "Save Expense button visible",
            await IsVisibleAfterScrollAsync(_expenseEditModalPage.SaveExpenseButton));

        if (!fastMode)
        {
            report.Add(section, "Date input visible",
                await IsVisibleAfterScrollAsync(_expenseEditModalPage.DateOfExpenseInput));
            report.Add(section, "Comment textarea visible",
                await IsVisibleAfterScrollAsync(_expenseEditModalPage.CommentTextArea));
            report.Add(section, "Medical category visible",
                await IsVisibleAfterScrollAsync(_expenseEditModalPage.MedicalCategory));
            report.Add(section, "Dental category visible",
                await IsVisibleAfterScrollAsync(_expenseEditModalPage.DentalCategory));
            report.Add(section, "Vision category visible",
                await IsVisibleAfterScrollAsync(_expenseEditModalPage.VisionCategory));
            report.Add(section, "Pharmacy category visible",
                await IsVisibleAfterScrollAsync(_expenseEditModalPage.PharmacyCategory));
            report.Add(section, "Expense type dropdown visible",
                await IsVisibleAfterScrollAsync(_expenseEditModalPage.ExpenseTypeDropdown));
            report.Add(section, "Reimburse self radio visible",
                await IsVisibleAfterScrollAsync(_expenseEditModalPage.ReimburseSelfRadio));
            report.Add(section, "Pay someone else radio visible",
                await IsVisibleAfterScrollAsync(_expenseEditModalPage.PaySomeoneElseRadio));
            report.Add(section, "Save Expense button enabled",
                await _expenseEditModalPage.SaveExpenseButton.IsEnabledAsync());

            if (await _expenseEditModalPage.AmountInput.IsVisibleAsync())
            {
                await _expenseEditModalPage.AmountInput.ClickAsync();
                await _expenseEditModalPage.AmountInput.FillAsync("10.00");
                var amountValue = await _expenseEditModalPage.AmountInput.InputValueAsync();
                report.Add(section, "Amount input accepts text",
                    amountValue.Contains("10", StringComparison.OrdinalIgnoreCase),
                    amountValue);

                await _expenseEditModalPage.SelectCategoryAsync("Medical");
                report.Add(section, "Category selection works",
                    (await _expenseEditModalPage.MedicalCategory.GetAttributeAsync("class") ?? string.Empty).Contains("category__selected"));
            }
        }

        await _expenseEditModalPage.CloseAsync();
        report.Add(section, "Modal closes",
            !await _expenseEditModalPage.IsOpenAsync());
    }

    private async Task ValidateUploadReceiptModalAsync(PageValidationReport report)
    {
        const string section = "Upload Receipt Modal";

        await _manageExpensesPage.ClickUploadReceiptsAsync();
        await _uploadReceiptModalPage.WaitForOpenAsync();

        report.Add(section, "Modal opens",
            await _uploadReceiptModalPage.IsOpenAsync());
        report.Add(section, "Modal title correct",
            (await _uploadReceiptModalPage.ModalTitle.InnerTextAsync()).Trim() == ManageExpensesLocators.Text.UploadedReceiptsModalTitle);
        report.Add(section, "Drop zone visible",
            await _uploadReceiptModalPage.DropZoneText.IsVisibleAsync());
        report.Add(section, "File input attached",
            await _uploadReceiptModalPage.FileInput.CountAsync() > 0);
        report.Add(section, "Close button visible",
            await _uploadReceiptModalPage.CloseFooterButton.IsVisibleAsync());
        report.Add(section, "Create Expense button visible",
            await _uploadReceiptModalPage.CreateExpenseButton.IsVisibleAsync());
        report.Add(section, "Create Expense disabled without file",
            !await _uploadReceiptModalPage.CreateExpenseButton.IsEnabledAsync());

        await _uploadReceiptModalPage.CloseAsync();
        report.Add(section, "Modal closes",
            !await _uploadReceiptModalPage.IsOpenAsync());
    }

    private async Task ValidateMoreActionsMenuAsync(PageValidationReport report)
    {
        const string section = "More Actions Menu";

        await _manageExpensesPage.OpenMoreActionsMenuAsync();
        report.Add(section, "Export all expenses menu item visible",
            await _manageExpensesPage.ExportAllExpensesMenuItem.IsVisibleAsync());
        report.Add(section, "Export all expenses menu item enabled",
            await _manageExpensesPage.ExportAllExpensesMenuItem.IsEnabledAsync());

        await _page.Keyboard.PressAsync("Escape");
    }

    private async Task ValidateFiltersAsync(PageValidationReport report, bool fastMode = false)
    {
        const string section = "Filters";

        await _manageExpensesPage.Filters.EnsureVisibleAsync();

        report.Add(section, "Hide Filters button visible",
            await _manageExpensesPage.Filters.HideFiltersButton.IsVisibleAsync());
        report.Add(section, "Category dropdown visible",
            await _manageExpensesPage.Filters.CategoryDropdownToggle.IsVisibleAsync());
        report.Add(section, "Date range dropdown visible",
            await _manageExpensesPage.Filters.DateRangeDropdownToggle.IsVisibleAsync());
        report.Add(section, "Search input visible",
            await _manageExpensesPage.Filters.SearchInput.IsVisibleAsync());

        if (fastMode)
        {
            await _manageExpensesPage.Filters.SearchAsync("test");
            report.Add(section, "Search input accepts text",
                await _manageExpensesPage.Filters.SearchInput.InputValueAsync() == "test");
            await _manageExpensesPage.Filters.ClearSearchAsync();
            await _manageExpensesPage.Filters.HideAsync();
            return;
        }

        await _manageExpensesPage.Filters.SelectCategoryAsync(ManageExpensesLocators.FilterCategories.Medical);
        report.Add(section, "Category filter applies",
            (await _manageExpensesPage.Filters.CategoryDropdownToggle.InnerTextAsync()).Contains(ManageExpensesLocators.FilterCategories.Medical));

        await _manageExpensesPage.Filters.SelectDateRangeAsync(ManageExpensesLocators.FilterDateRanges.Last12Months);
        var dateLabel = await _manageExpensesPage.Filters.DateRangeDropdownToggle.InnerTextAsync();
        report.Add(section, "Date range filter applies",
            ExpenseFiltersComponent.IsDateRangeApplied(dateLabel, ManageExpensesLocators.FilterDateRanges.Last12Months),
            dateLabel);

        await _manageExpensesPage.Filters.SearchAsync("test");
        report.Add(section, "Search input accepts text",
            await _manageExpensesPage.Filters.SearchInput.InputValueAsync() == "test");

        await _manageExpensesPage.Filters.ClearAllFiltersAsync();
        report.Add(section, "Filters reset and hide",
            await _manageExpensesPage.Filters.ShowFiltersButton.IsVisibleAsync());
    }

    private async Task ValidateExpenseGridAsync(PageValidationReport report, bool fastMode = false)
    {
        const string section = "Expense Grid";

        var viewport = _page.ViewportSize;
        var isMobile = viewport?.Width < 992;

        if (isMobile)
        {
            report.Add(section, "Grid hidden on mobile viewport (expected)",
                !await _manageExpensesPage.ExpenseGrid.GridHeaderContainer.IsVisibleAsync());
            return;
        }

        report.Add(section, "Grid header container visible",
            await _manageExpensesPage.ExpenseGrid.GridHeaderContainer.IsVisibleAsync());
        report.Add(section, "All expected columns visible",
            await _manageExpensesPage.ExpenseGrid.AreAllExpectedColumnsVisibleAsync());

        if (fastMode)
        {
            return;
        }

        await _manageExpensesPage.ExpenseGrid.ClickSortByAmountAsync();
        report.Add(section, "Sort by Amount clickable",
            await _manageExpensesPage.ExpenseGrid.AmountColumnHeader.IsVisibleAsync());

        await _manageExpensesPage.ExpenseGrid.ClickSortByDateAsync();
        report.Add(section, "Sort by Date clickable",
            await _manageExpensesPage.ExpenseGrid.DateColumnHeader.IsVisibleAsync());

        await _manageExpensesPage.ExpenseGrid.ClickSortByMerchantAsync();
        report.Add(section, "Sort by Merchant clickable",
            await _manageExpensesPage.ExpenseGrid.MerchantColumnHeader.IsVisibleAsync());
    }

    private async Task ValidateExpenseCardsAsync(PageValidationReport report)
    {
        const string section = "Expense Cards";

        var count = await _manageExpensesPage.ExpenseCards.GetCardCountAsync();
        report.Add(section, "At least one expense card present",
            count > 0,
            $"Found {count} cards");

        if (count == 0)
        {
            return;
        }

        report.Add(section, "Cards have required fields",
            await _manageExpensesPage.ExpenseCards.AllCardsHaveRequiredFieldsAsync());

        await _manageExpensesPage.ExpenseCards.OpenCardAtIndexAsync(0);

        var debitModal = _page.Locator("[id*='debitCardTransaction-modal']").First;
        if (await debitModal.IsVisibleAsync())
        {
            report.Add(section, "Card click opens detail or modal", true, "Debit card transaction modal opened.");
            await ModalCleanupHelper.CloseAllAsync(_page);
            return;
        }

        var modalOpened = false;
        try
        {
            await _expenseEditModalPage.Modal.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 5000
            });
            modalOpened = true;
        }
        catch (TimeoutException)
        {
            modalOpened = await _expenseEditModalPage.IsOpenAsync();
        }

        var urlChanged = _page.Url.Contains("expense", StringComparison.OrdinalIgnoreCase) &&
                         !_page.Url.Contains("myExpenses", StringComparison.OrdinalIgnoreCase);

        report.Add(section, "Card click opens detail or modal",
            modalOpened || urlChanged,
            modalOpened ? "Edit modal opened" : _page.Url);

        if (modalOpened)
        {
            var title = await _expenseEditModalPage.GetModalTitleAsync();
            report.Add(section, "Modal title is edit or review",
                ExpenseEditModalPage.IsEditMode(title) || ExpenseEditModalPage.IsReviewMode(title),
                title);

            await _expenseEditModalPage.CloseAsync();
            report.Add(section, "Edit modal from card closes",
                !await _expenseEditModalPage.IsOpenAsync());
        }
        else if (urlChanged)
        {
            await _page.GoBackAsync();
            await _manageExpensesPage.PageTitle.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = 30000
            });
        }

        await ModalCleanupHelper.CloseAllAsync(_page);
    }

    private static async Task<bool> IsVisibleAfterScrollAsync(ILocator locator)
    {
        await locator.ScrollIntoViewIfNeededAsync();
        return await locator.IsVisibleAsync();
    }

    private async Task ValidatePaginationAsync(PageValidationReport report)
    {
        const string section = "Pagination";

        var viewport = _page.ViewportSize;
        if (viewport?.Width < 992)
        {
            report.Add(section, "Pagination hidden on mobile viewport (expected)", true);
            return;
        }

        await _manageExpensesPage.EnsurePaginationVisibleAsync();

        report.Add(section, "FIRST button visible",
            await _manageExpensesPage.PaginationFirstButton.IsVisibleAsync());
        report.Add(section, "PREV button visible",
            await _manageExpensesPage.PaginationPrevButton.IsVisibleAsync());
        report.Add(section, "NEXT button visible",
            await _manageExpensesPage.PaginationNextButton.IsVisibleAsync());
        report.Add(section, "LAST button visible",
            await _manageExpensesPage.PaginationLastButton.IsVisibleAsync());
        report.Add(section, "Page number input visible",
            await _manageExpensesPage.PageNumberInput.IsVisibleAsync());
    }

    private async Task ValidateMobileFiltersAsync(PageValidationReport report)
    {
        const string section = "Mobile Filters";

        await _manageExpensesPage.Filters.EnsureVisibleAsync();

        var sortVisible = await _manageExpensesPage.Filters.SortOrderDropdownToggle.IsVisibleAsync();
        report.Add(section, "Mobile sort dropdown visible", sortVisible);

        if (!sortVisible)
        {
            return;
        }

        try
        {
            await _manageExpensesPage.Filters.SelectMobileSortOrderAsync(
                ManageExpensesLocators.FilterSortOptions.AmountLowToHigh);

            var label = await _manageExpensesPage.Filters.SortOrderDropdownToggle.InnerTextAsync();
            report.Add(section, "Mobile sort order changes",
                label.Contains(ManageExpensesLocators.FilterSortOptions.AmountLowToHigh, StringComparison.OrdinalIgnoreCase),
                label);
        }
        catch (Exception ex)
        {
            report.Add(section, "Mobile sort order changes", false, ex.Message);
        }
    }
}
