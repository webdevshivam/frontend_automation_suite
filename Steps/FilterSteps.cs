using Reqnroll;
using UITestAutomation.Infrastructure.Helpers;
using UITestAutomation.Tests.Support;

namespace UITestAutomation.Steps;

[Binding]
public sealed class FilterSteps
{
    /// <summary>Fragment always present in the Manage Expenses page URL - used to confirm we did not navigate away.</summary>
    private const string ManageExpensesUrlMarker = "myExpenses";

    /// <summary>Keyboard key that triggers the search from the filter input.</summary>
    private const string SubmitSearchKey = "Enter";

    /// <summary>
    /// Time to let the results list refresh after a search before we assert on it.
    /// Searching filters the list client-side with a small delay, so we pause briefly.
    /// </summary>
    private const int SearchResultsSettleMs = 500;

    private readonly ScenarioState _state;

    public FilterSteps(ScenarioState state) => _state = state;

    [When("I search expenses for {string}")]
    public async Task WhenISearchExpensesFor(string searchText)
    {
        await _state.ManageExpensesPage.Filters.EnsureVisibleAsync();
        await _state.ManageExpensesPage.Filters.SearchInput.FillAsync(searchText);
    }

    [When("I submit the expense search")]
    public async Task WhenISubmitTheExpenseSearch()
    {
        await _state.Page.Keyboard.PressAsync(SubmitSearchKey);
        await Task.Delay(SearchResultsSettleMs);
    }

    [Then("the page stays on Manage Expenses without crashing")]
    public async Task ThenThePageStaysOnManageExpensesWithoutCrashing()
    {
        try
        {
            var page = _state.ManageExpensesPage;

            Assert.That(_state.Page.Url, Does.Contain(ManageExpensesUrlMarker).IgnoreCase);
            Assert.That(PageNavigationHelper.IsLoginPage(_state.Page.Url), Is.False,
                "A non-matching search must not bounce the user to the login page.");

            // Zero results is the expected outcome; we only care that the page did not crash.
            var cardCount = await page.ExpenseCards.GetCardCountAsync();
            Assert.That(cardCount, Is.GreaterThanOrEqualTo(0), "Search with nonsense text should not crash the page.");
        }
        finally
        {
            // Always clear the search so the next scenario starts from a clean filter, even if an assertion failed.
            await _state.ManageExpensesPage.Filters.ClearSearchAsync();
        }
    }

    [Then("the Manage Expenses page title is still visible")]
    public async Task ThenTheManageExpensesPageTitleIsStillVisible()
    {
        try
        {
            var page = _state.ManageExpensesPage;

            Assert.That(await page.PageTitle.IsVisibleAsync(), Is.True);
            Assert.That(_state.Page.Url, Does.Contain(ManageExpensesUrlMarker).IgnoreCase);
        }
        finally
        {
            await _state.ManageExpensesPage.Filters.ClearSearchAsync();
        }
    }
}
