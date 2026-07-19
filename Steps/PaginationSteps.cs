using Reqnroll;
using UITestAutomation.Tests.Support;

namespace UITestAutomation.Steps;

[Binding]
public sealed class PaginationSteps
{
    private readonly ScenarioState _state;

    public PaginationSteps(ScenarioState state) => _state = state;

    [When("all expenses fit on a single page")]
    public async Task WhenAllExpensesFitOnASinglePage()
    {
        // Scroll the pagination bar into view and wait for it - there is only one page of results.
        await _state.ManageExpensesPage.EnsurePaginationVisibleAsync();
    }

    [Then("all pagination navigation controls are disabled")]
    public async Task ThenAllPaginationNavigationControlsAreDisabled()
    {
        var page = _state.ManageExpensesPage;

        // With a single page, none of the navigation controls should be usable.
        Assert.That(await page.PaginationFirstButton.IsEnabledAsync(), Is.False, "FIRST should be disabled.");
        Assert.That(await page.PaginationPrevButton.IsEnabledAsync(), Is.False, "PREV should be disabled.");
        Assert.That(await page.PaginationNextButton.IsEnabledAsync(), Is.False, "NEXT should be disabled.");
        Assert.That(await page.PaginationLastButton.IsEnabledAsync(), Is.False, "LAST should be disabled.");
        Assert.That(await page.PageNumberInput.IsEnabledAsync(), Is.False, "Page number input should be disabled.");
    }
}
