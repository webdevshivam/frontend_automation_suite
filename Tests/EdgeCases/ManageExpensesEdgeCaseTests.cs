using System.Text.RegularExpressions;
using Microsoft.Playwright;
using UITestAutomation.Locators;
using UITestAutomation.Models;

namespace UITestAutomation.Tests.EdgeCases;

/// <summary>
/// Scenarios not covered by the full-page smoke validator (validation rules, disabled states, menu behavior).
/// </summary>
[Collection("ManageExpenses")]
public sealed class ManageExpensesEdgeCaseTests : Fixtures.ManageExpensesTestBase
{
    public ManageExpensesEdgeCaseTests(Fixtures.SharedBrowserSession browserSession)
        : base(browserSession)
    {
    }

    [Fact]
    public async Task ExpenseEditModal_AmountBelowMinimum_ShowsValidation()
    {
        await RunTestAsync(nameof(ExpenseEditModal_AmountBelowMinimum_ShowsValidation), async () =>
        {
            await ManageExpensesPage.ClickAddExpenseAsync();
            await ExpenseEditModalPage.WaitForOpenAsync();

            await ExpenseEditModalPage.AmountInput.FillAsync("0");
            await ExpenseEditModalPage.SaveExpenseButton.ClickAsync();

            var validationMessage = ExpenseEditModalPage.Modal.GetByText(ExpenseValidationMessages.AmountMinimum);
            await Assertions.Expect(validationMessage).ToBeVisibleAsync();
        });
    }

    [Fact]
    public async Task ExpenseEditModal_EmptyMerchant_AllowsSaveAttempt()
    {
        await RunTestAsync(nameof(ExpenseEditModal_EmptyMerchant_AllowsSaveAttempt), async () =>
        {
            await ManageExpensesPage.ClickAddExpenseAsync();
            await ExpenseEditModalPage.WaitForOpenAsync();

            await ExpenseEditModalPage.FillExpenseFormAsync(new ExpenseFormData
            {
                Amount = "10.00",
                DateOfExpense = "05/28/2026",
                Category = "Medical"
            });

            Assert.True(await ExpenseEditModalPage.SaveExpenseButton.IsEnabledAsync());
        });
    }

    [Fact]
    public async Task ExpenseEditModal_SelectDentalCategory_UpdatesSelection()
    {
        await RunTestAsync(nameof(ExpenseEditModal_SelectDentalCategory_UpdatesSelection), async () =>
        {
            await ManageExpensesPage.ClickAddExpenseAsync();
            await ExpenseEditModalPage.WaitForOpenAsync();
            await ExpenseEditModalPage.SelectCategoryAsync("Dental");

            await Assertions.Expect(ExpenseEditModalPage.DentalCategory).ToHaveClassAsync(new Regex("category__selected"));
        });
    }

    [Fact]
    public async Task Pagination_OnSinglePage_AllNavigationDisabled()
    {
        await RunTestAsync(nameof(Pagination_OnSinglePage_AllNavigationDisabled), async () =>
        {
            await ManageExpensesPage.EnsurePaginationVisibleAsync();

            Assert.False(await ManageExpensesPage.PaginationFirstButton.IsEnabledAsync());
            Assert.False(await ManageExpensesPage.PaginationPrevButton.IsEnabledAsync());
            Assert.False(await ManageExpensesPage.PaginationNextButton.IsEnabledAsync());
            Assert.False(await ManageExpensesPage.PaginationLastButton.IsEnabledAsync());
            Assert.False(await ManageExpensesPage.PageNumberInput.IsEnabledAsync());
        });
    }

    [Fact]
    public async Task MoreActionsMenu_ClosesAfterSelection()
    {
        await RunTestAsync(nameof(MoreActionsMenu_ClosesAfterSelection), async () =>
        {
            await ManageExpensesPage.OpenMoreActionsMenuAsync();
            await ManageExpensesPage.ExportAllExpensesMenuItem.ClickAsync();

            await Task.Delay(500);
            var menuVisible = await ManageExpensesPage.ExportAllExpensesMenuItem.IsVisibleAsync();
            Assert.False(menuVisible);
        });
    }
}
