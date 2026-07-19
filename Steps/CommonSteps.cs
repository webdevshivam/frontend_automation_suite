using Reqnroll;
using UITestAutomation.Tests.Support;

namespace UITestAutomation.Steps;

[Binding]
public sealed class CommonSteps
{
    private readonly ScenarioState _state;

    public CommonSteps(ScenarioState state) => _state = state;

    [Given("I am on the Manage Expenses page")]
    public void GivenIAmOnTheManageExpensesPage()
    {
        // Nothing to do here: the BeforeScenario hook has already opened the shared browser
        // and left it on a clean Manage Expenses page. Touching the page confirms it exists.
        _ = _state.Page;
    }
}
