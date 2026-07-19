using Reqnroll;
using Reqnroll.BoDi;
using UITestAutomation.Core.Reporting;
using UITestAutomation.Infrastructure.Helpers;
using UITestAutomation.Infrastructure.Logging;
using UITestAutomation.Tests.Fixtures;
using UITestAutomation.Tests.Support;

namespace UITestAutomation.Hooks;

/// <summary>
/// Reqnroll replacement for the old NUnit [SetUpFixture] and ManageExpensesTestBase.RunTestAsync wrapper.
/// One shared browser for the whole run; per-scenario prepare/cleanup, screenshot-on-failure, and reporting.
/// </summary>
[Binding]
public sealed class ManageExpensesHooks
{
    /// <summary>
    /// Text used in the HTML report to group results when a scenario has no tags.
    /// (Normally the first tag, e.g. "ManageExpenses", is used.)
    /// </summary>
    private const string DefaultResultGroup = "ManageExpenses";

    /// <summary>Status label written to the report for a scenario that finished without errors.</summary>
    private const string PassedStatus = "Passed";

    /// <summary>Status label written to the report for a scenario that threw an error.</summary>
    private const string FailedStatus = "Failed";

    /// <summary>
    /// The single browser shared by every scenario. It is started lazily on the first scenario
    /// (see <see cref="PrepareScenarioAsync"/>) rather than in [BeforeTestRun], so that running only the
    /// manual login test - which has no scenarios - never opens this browser and cannot lock the
    /// persistent Chrome profile that the login test needs.
    /// </summary>
    private static SharedBrowserSession? _browserSession;

    private readonly IObjectContainer _objectContainer;
    private readonly ScenarioContext _scenarioContext;
    private DateTime _scenarioStartedAtUtc;

    public ManageExpensesHooks(IObjectContainer objectContainer, ScenarioContext scenarioContext)
    {
        _objectContainer = objectContainer;
        _scenarioContext = scenarioContext;
    }

    [BeforeScenario]
    public async Task PrepareScenarioAsync()
    {
        _scenarioStartedAtUtc = DateTime.UtcNow;

        // Start the shared browser the first time a scenario actually runs, then reuse it for the rest.
        if (_browserSession is null)
        {
            _browserSession = new SharedBrowserSession();
            await _browserSession.InitializeAsync();
        }

        // Reset the page to a clean Manage Expenses state (closes leftover modals, reopens if needed).
        await _browserSession.PrepareForTestAsync();

        var page = _browserSession.Page
            ?? throw new InvalidOperationException("Browser session is not ready - the page was not created.");

        // Share one set of page objects with every [Binding] step class in this scenario via Reqnroll's DI.
        _objectContainer.RegisterInstanceAs(new ScenarioState(page));

        TestLogger.Instance.Information("Running scenario: {Scenario}", _scenarioContext.ScenarioInfo.Title);
    }

    [AfterScenario]
    public async Task FinishScenarioAsync()
    {
        // Should never be null here (BeforeScenario starts it), but guard so cleanup never throws.
        if (_browserSession is null)
        {
            return;
        }

        var scenarioName = _scenarioContext.ScenarioInfo.Title;

        // Reqnroll sets TestError only when a step failed; null means the scenario passed.
        var scenarioError = _scenarioContext.TestError;
        var didPass = scenarioError is null;

        var screenshotPath = didPass
            ? null
            : await TryCaptureFailureScreenshotAsync(scenarioName);

        if (!didPass)
        {
            TestLogger.Instance.Error(scenarioError, "Scenario failed: {Scenario}", scenarioName);
        }

        RecordResult(scenarioName, didPass, scenarioError, screenshotPath);

        try
        {
            // Light cleanup between scenarios - close modals/filters without reloading the page.
            await _browserSession.CleanupAfterTestAsync();
        }
        catch (Exception cleanupError)
        {
            TestLogger.Instance.Warning(cleanupError, "Post-scenario cleanup failed for {Scenario}", scenarioName);
        }
    }

    [AfterTestRun]
    public static async Task DisposeSharedBrowserAsync()
    {
        // Only dispose if at least one scenario actually started the browser.
        if (_browserSession is not null)
        {
            await _browserSession.DisposeAsync();
            _browserSession = null;
        }
    }

    /// <summary>
    /// Captures a screenshot for a failed scenario. Returns null if screenshots are disabled,
    /// the page is already gone, or the capture itself fails (so reporting can still continue).
    /// </summary>
    private async Task<string?> TryCaptureFailureScreenshotAsync(string scenarioName)
    {
        try
        {
            var page = _browserSession?.Page;
            if (page is null || page.IsClosed)
            {
                return null;
            }

            return await ScreenshotHelper.CaptureAsync(page, scenarioName);
        }
        catch (Exception screenshotError)
        {
            TestLogger.Instance.Warning(screenshotError, "Failed to capture screenshot for {Scenario}", scenarioName);
            return null;
        }
    }

    private void RecordResult(string scenarioName, bool didPass, Exception? scenarioError, string? screenshotPath)
    {
        // Group the result under the scenario's first tag (e.g. "ManageExpenses") in the HTML report.
        var resultGroup = _scenarioContext.ScenarioInfo.Tags.FirstOrDefault() ?? DefaultResultGroup;

        TestResultCollector.Add(new TestCaseResult
        {
            TestName = scenarioName,
            ClassName = resultGroup,
            Status = didPass ? PassedStatus : FailedStatus,
            Duration = DateTime.UtcNow - _scenarioStartedAtUtc,
            ErrorMessage = scenarioError?.Message,
            ScreenshotPath = screenshotPath
        });
    }
}
