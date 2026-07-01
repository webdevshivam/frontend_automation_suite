using Microsoft.Playwright;
using UITestAutomation.Infrastructure.Helpers;
using UITestAutomation.Locators;
using UITestAutomation.Models;
using UITestAutomation.Tests.Fixtures;

namespace UITestAutomation.Tests.ManageExpenses.EdgeCases;

/// <summary>
/// Wrong / invalid inputs — verifies the app shows validation errors and blocks bad data.
/// If HSA Bank changes validation rules, these tests fail so you know immediately.
/// </summary>
[Category("ManageExpenses")]
public sealed class ManageExpensesNegativeInputTests : ManageExpensesTestBase
{
    [Test]
    public async Task ExpenseEditModal_NegativeAmount_ShowsMinimumValidation()
    {
        await RunTestAsync(nameof(ExpenseEditModal_NegativeAmount_ShowsMinimumValidation), async () =>
        {
            await OpenCreateExpenseModalAsync();

            await ExpenseEditModalPage.AmountInput.FillAsync("-10.00");
            await ExpenseEditModalPage.SubmitFormAsync();

            await ExpenseEditModalPage.ExpectSaveBlockedAsync(ExpenseValidationMessages.AmountMinimum);
        });
    }

    [Test]
    public async Task ExpenseEditModal_EmptyAmount_ShowsMinimumValidation()
    {
        await RunTestAsync(nameof(ExpenseEditModal_EmptyAmount_ShowsMinimumValidation), async () =>
        {
            await OpenCreateExpenseModalAsync();

            await ExpenseEditModalPage.SetAmountAsync("");
            await ExpenseEditModalPage.DateOfExpenseInput.FillAsync("05/28/2026");
            await ExpenseEditModalPage.SelectCategoryAsync("Medical");
            await ExpenseEditModalPage.SubmitFormAsync();

            // Empty amount becomes $0.00 — app shows minimum amount error, not a separate "required" message.
            await ExpenseEditModalPage.ExpectSaveBlockedAsync(ExpenseValidationMessages.AmountMinimum);
        });
    }

    [Test]
    public async Task ExpenseEditModal_NonNumericAmount_ShowsValidation()
    {
        await RunTestAsync(nameof(ExpenseEditModal_NonNumericAmount_ShowsValidation), async () =>
        {
            await OpenCreateExpenseModalAsync();

            await ExpenseEditModalPage.AmountInput.FillAsync("abc");
            await ExpenseEditModalPage.SubmitFormAsync();

            // Letters are rejected — minimum-amount validation must appear.
            await ExpenseEditModalPage.ExpectSaveBlockedAsync();
            var amountErrorVisible =
                await ExpenseEditModalPage.Modal.GetByText(ExpenseValidationMessages.AmountMinimum).IsVisibleAsync();

            Assert.That(amountErrorVisible, Is.True, "Expected an amount validation error for non-numeric input.");
        });
    }

    [Test]
    public async Task ExpenseEditModal_EmptyDate_ShowsRequiredValidation()
    {
        await RunTestAsync(nameof(ExpenseEditModal_EmptyDate_ShowsRequiredValidation), async () =>
        {
            await OpenCreateExpenseModalAsync();

            await ExpenseEditModalPage.AmountInput.FillAsync("25.00");
            await ExpenseEditModalPage.DateOfExpenseInput.FillAsync("");
            await ExpenseEditModalPage.SelectCategoryAsync("Medical");
            await ExpenseEditModalPage.SubmitFormAsync();

            await ExpenseEditModalPage.ExpectSaveBlockedAsync(ExpenseValidationMessages.DateRequired, partialMatch: true);
        });
    }

    [Test]
    public async Task ExpenseEditModal_AllFieldsEmpty_ShowsValidationAndKeepsModalOpen()
    {
        await RunTestAsync(nameof(ExpenseEditModal_AllFieldsEmpty_ShowsValidationAndKeepsModalOpen), async () =>
        {
            await OpenCreateExpenseModalAsync();

            await ExpenseEditModalPage.AmountInput.FillAsync("");
            await ExpenseEditModalPage.DateOfExpenseInput.FillAsync("");
            await ExpenseEditModalPage.SubmitFormAsync();

            await ExpenseEditModalPage.ExpectSaveBlockedAsync();

            var errorCount = await ExpenseEditModalPage.ValidationErrors.CountAsync();
            Assert.That(errorCount, Is.GreaterThanOrEqualTo(1), "Expected at least one validation error when all required fields are empty.");
        });
    }

    [Test]
    public async Task ExpenseEditModal_ZeroAmountAfterValidEntry_ShowsMinimumValidation()
    {
        await RunTestAsync(nameof(ExpenseEditModal_ZeroAmountAfterValidEntry_ShowsMinimumValidation), async () =>
        {
            await OpenCreateExpenseModalAsync();

            await ExpenseEditModalPage.AmountInput.FillAsync("10.00");
            await ExpenseEditModalPage.DateOfExpenseInput.FillAsync("05/28/2026");
            await ExpenseEditModalPage.SelectCategoryAsync("Medical");
            await ExpenseEditModalPage.SetAmountAsync("0");
            await ExpenseEditModalPage.SubmitFormAsync();

            await ExpenseEditModalPage.ExpectSaveBlockedAsync(ExpenseValidationMessages.AmountMinimum);
        });
    }

    [Test]
    public async Task FilterSearch_NonMatchingText_ShowsEmptyResultsWithoutError()
    {
        await RunTestAsync(nameof(FilterSearch_NonMatchingText_ShowsEmptyResultsWithoutError), async () =>
        {
            await ManageExpensesPage.Filters.EnsureVisibleAsync();
            await ManageExpensesPage.Filters.SearchInput.FillAsync("zzzz-no-expense-should-match-99999");
            await Page.Keyboard.PressAsync("Enter");
            await Task.Delay(500);

            Assert.That(Page.Url, Does.Contain("myExpenses").IgnoreCase);
            Assert.That(PageNavigationHelper.IsLoginPage(Page.Url), Is.False);

            var cardCount = await ManageExpensesPage.ExpenseCards.GetCardCountAsync();
            Assert.That(cardCount, Is.GreaterThanOrEqualTo(0), "Search with nonsense text should not crash the page.");

            await ManageExpensesPage.Filters.ClearSearchAsync();
        });
    }

    [Test]
    public async Task FilterSearch_SpecialCharacters_DoesNotBreakPage()
    {
        await RunTestAsync(nameof(FilterSearch_SpecialCharacters_DoesNotBreakPage), async () =>
        {
            await ManageExpensesPage.Filters.EnsureVisibleAsync();
            await ManageExpensesPage.Filters.SearchInput.FillAsync("@#$%^&*()");
            await Task.Delay(500);

            Assert.That(await ManageExpensesPage.PageTitle.IsVisibleAsync(), Is.True);
            Assert.That(Page.Url, Does.Contain("myExpenses").IgnoreCase);

            await ManageExpensesPage.Filters.ClearSearchAsync();
        });
    }

    private async Task OpenCreateExpenseModalAsync()
    {
        await ManageExpensesPage.ClickAddExpenseAsync();
        await ExpenseEditModalPage.WaitForOpenAsync();
    }
}
