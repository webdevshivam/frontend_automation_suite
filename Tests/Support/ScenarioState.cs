using Microsoft.Playwright;
using UITestAutomation.PageObjects.ExpenseManagement;
using UITestAutomation.PageObjects.Navigation;

namespace UITestAutomation.Tests.Support;

/// <summary>
/// Per-scenario state shared across all [Binding] step classes through Reqnroll's DI container.
/// Holds the active Playwright page and the page objects, so step definitions stay thin wrappers.
/// </summary>
public sealed class ScenarioState
{
    public IPage Page { get; }
    public ManageExpensesPage ManageExpensesPage { get; }
    public NavigationMenuPage NavigationMenuPage { get; }
    public ExpenseEditModalPage ExpenseEditModalPage { get; }
    public UploadReceiptModalPage UploadReceiptModalPage { get; }

    public ScenarioState(IPage page)
    {
        Page = page;
        ManageExpensesPage = new ManageExpensesPage(page);
        NavigationMenuPage = new NavigationMenuPage(page);
        ExpenseEditModalPage = new ExpenseEditModalPage(page);
        UploadReceiptModalPage = new UploadReceiptModalPage(page);
    }
}
