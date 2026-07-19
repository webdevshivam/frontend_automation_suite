using Reqnroll;
using UITestAutomation.Tests.Support;

namespace UITestAutomation.Steps;

[Binding]
public sealed class MoreActionsSteps
{
    /// <summary>
    /// The only item exercised in the More Actions menu today. Kept as a constant so the
    /// scenario text and the step stay in sync, and unexpected items fail clearly.
    /// </summary>
    private const string ExportAllExpensesItem = "Export all expenses";

    /// <summary>
    /// Time to let the menu finish its close animation before we assert it is gone.
    /// The menu hides with a short CSS transition, so checking immediately can be flaky.
    /// </summary>
    private const int MenuCloseAnimationMs = 500;

    private readonly ScenarioState _state;

    public MoreActionsSteps(ScenarioState state) => _state = state;

    [When("I open the More Actions menu")]
    public async Task WhenIOpenTheMoreActionsMenu()
    {
        await _state.ManageExpensesPage.OpenMoreActionsMenuAsync();
    }

    [When("I click the {string} menu item")]
    public async Task WhenIClickTheMenuItem(string menuItem)
    {
        if (!menuItem.Equals(ExportAllExpensesItem, StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                $"Unsupported More Actions item '{menuItem}'. Only '{ExportAllExpensesItem}' is wired up.",
                nameof(menuItem));
        }

        await _state.ManageExpensesPage.ExportAllExpensesMenuItem.ClickAsync();
    }

    [Then("the More Actions menu is closed")]
    public async Task ThenTheMoreActionsMenuIsClosed()
    {
        await Task.Delay(MenuCloseAnimationMs);

        var menuStillVisible = await _state.ManageExpensesPage.ExportAllExpensesMenuItem.IsVisibleAsync();
        Assert.That(menuStillVisible, Is.False, "The More Actions menu should close after choosing an option.");
    }
}
