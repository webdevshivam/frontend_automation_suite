using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Reqnroll;
using UITestAutomation.Locators;
using UITestAutomation.Models;
using UITestAutomation.PageObjects.ExpenseManagement;
using UITestAutomation.Tests.Support;

namespace UITestAutomation.Steps;

[Binding]
public sealed class ExpenseModalSteps
{
    /// <summary>
    /// CSS class the app adds to a category tile once it is selected. We assert on this class
    /// (not exact text) so the check keeps working if surrounding markup changes.
    /// </summary>
    private const string SelectedCategoryCssClass = "category__selected";

    private readonly ScenarioState _state;

    public ExpenseModalSteps(ScenarioState state) => _state = state;

    // Short-hand for the modal page object used by every step here.
    private ExpenseEditModalPage Modal => _state.ExpenseEditModalPage;

    [When("I open the Create expense modal")]
    public async Task WhenIOpenTheCreateExpenseModal()
    {
        await _state.ManageExpensesPage.ClickAddExpenseAsync();
        await Modal.WaitForOpenAsync();
    }

    [When("I enter {string} in the amount field")]
    public async Task WhenIEnterInTheAmountField(string amount)
    {
        // An empty value clears the field, which the app treats as $0.00.
        await Modal.AmountInput.FillAsync(amount);
    }

    [When("I clear the amount field")]
    public async Task WhenIClearTheAmountField()
    {
        await Modal.AmountInput.FillAsync(string.Empty);
    }

    [When("I clear the date field")]
    public async Task WhenIClearTheDateField()
    {
        await Modal.DateOfExpenseInput.FillAsync(string.Empty);
    }

    [When("I select the {string} category")]
    public async Task WhenISelectTheCategory(string category)
    {
        await Modal.SelectCategoryAsync(category);
    }

    [When("I fill the expense form with amount {string} date {string} category {string} and no merchant")]
    public async Task WhenIFillTheExpenseFormWithoutMerchant(string amount, string date, string category)
    {
        await Modal.FillExpenseFormAsync(new ExpenseFormData
        {
            Amount = amount,
            DateOfExpense = date,
            Category = category
        });
    }

    [When("I submit the expense form")]
    public async Task WhenISubmitTheExpenseForm()
    {
        await Modal.SubmitFormAsync();
    }

    [Then("I should see the amount minimum validation error")]
    public async Task ThenIShouldSeeTheAmountMinimumValidationError()
    {
        await Modal.ExpectSaveBlockedAsync(ExpenseValidationMessages.AmountMinimum);
    }

    [Then("I should see the date required validation")]
    public async Task ThenIShouldSeeTheDateRequiredValidation()
    {
        // partialMatch: the app may append extra text after the core "field is required" message.
        await Modal.ExpectSaveBlockedAsync(ExpenseValidationMessages.DateRequired, partialMatch: true);
    }

    [Then("the Save button should be enabled")]
    public async Task ThenTheSaveButtonShouldBeEnabled()
    {
        Assert.That(await Modal.SaveExpenseButton.IsEnabledAsync(), Is.True);
    }

    [Then("the {string} category should be selected")]
    public async Task ThenTheCategoryShouldBeSelected(string category)
    {
        var categoryTile = ResolveCategoryTile(category);
        await Assertions.Expect(categoryTile).ToHaveClassAsync(new Regex(SelectedCategoryCssClass));
    }

    [Then("the modal stays open with at least one validation error")]
    public async Task ThenTheModalStaysOpenWithAtLeastOneValidationError()
    {
        await Modal.ExpectSaveBlockedAsync();

        var errorCount = await Modal.ValidationErrors.CountAsync();
        Assert.That(errorCount, Is.GreaterThanOrEqualTo(1),
            "Expected at least one validation error when all required fields are empty.");
    }

    /// <summary>
    /// Maps a category name from the feature file to its tile locator.
    /// Throws a clear error for an unknown name so a typo in a scenario fails loudly
    /// instead of silently checking the wrong tile.
    /// </summary>
    private ILocator ResolveCategoryTile(string category) => category.ToLowerInvariant() switch
    {
        "medical" => Modal.MedicalCategory,
        "dental" => Modal.DentalCategory,
        "vision" => Modal.VisionCategory,
        "pharmacy" => Modal.PharmacyCategory,
        _ => throw new ArgumentException(
            $"Unknown expense category '{category}'. Expected Medical, Dental, Vision, or Pharmacy.",
            nameof(category))
    };
}
