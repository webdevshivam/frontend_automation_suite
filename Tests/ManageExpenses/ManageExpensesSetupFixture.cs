using UITestAutomation.Tests.Fixtures;

namespace UITestAutomation.Tests.ManageExpenses;

/// <summary>
/// NUnit equivalent of xUnit's [Collection("ManageExpenses")] — one shared browser for all Manage Expenses tests.
/// Applies to this namespace and all nested namespaces (Smoke, EdgeCases).
/// </summary>
[SetUpFixture]
public sealed class ManageExpensesSetupFixture
{
    internal static SharedBrowserSession BrowserSession { get; private set; } = null!;

    [OneTimeSetUp]
    public async Task RunBeforeAnyTests()
    {
        BrowserSession = new SharedBrowserSession();
        await BrowserSession.InitializeAsync();
    }

    [OneTimeTearDown]
    public async Task RunAfterAllTests()
    {
        if (BrowserSession is not null)
        {
            await BrowserSession.DisposeAsync();
        }
    }
}
