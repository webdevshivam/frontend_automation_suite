using Microsoft.Playwright;
using UITestAutomation.Configuration;
using UITestAutomation.Core.Reporting;
using UITestAutomation.Infrastructure.Helpers;
using UITestAutomation.Infrastructure.Logging;
using UITestAutomation.PageObjects.ExpenseManagement;
using UITestAutomation.PageObjects.Navigation;

namespace UITestAutomation.Tests.Fixtures;

public abstract class ManageExpensesTestBase
{
    private readonly SharedBrowserSession _browserSession;

    protected ManageExpensesTestBase(SharedBrowserSession browserSession)
    {
        _browserSession = browserSession;
    }

    protected TestSettings Settings { get; private set; } = null!;
    protected IPage Page => _browserSession.Page ?? throw new InvalidOperationException("Browser session is not ready.");
    protected ManageExpensesPage ManageExpensesPage { get; private set; } = null!;
    protected NavigationMenuPage NavigationMenuPage { get; private set; } = null!;
    protected ExpenseEditModalPage ExpenseEditModalPage { get; private set; } = null!;
    protected UploadReceiptModalPage UploadReceiptModalPage { get; private set; } = null!;

    protected void InitializePageObjects()
    {
        ManageExpensesPage = new ManageExpensesPage(Page);
        NavigationMenuPage = new NavigationMenuPage(Page);
        ExpenseEditModalPage = new ExpenseEditModalPage(Page);
        UploadReceiptModalPage = new UploadReceiptModalPage(Page);
    }

    protected async Task RunTestAsync(string testName, Func<Task> testBody)
    {
        var className = GetType().Name;
        var testStart = DateTime.UtcNow;
        string? screenshotPath = null;

        try
        {
            Settings = ConfigurationProvider.Current;
            await _browserSession.PrepareForTestAsync();
            InitializePageObjects();

            TestLogger.Instance.Information("Running test: {TestName}", testName);
            await testBody();

            RecordTestResult(testName, className, "Passed", null, null, testStart);
        }
        catch (Exception ex)
        {
            try
            {
                if (Page is not null && !Page.IsClosed)
                {
                    screenshotPath = await ScreenshotHelper.CaptureAsync(Page, testName);
                }
            }
            catch (Exception screenshotEx)
            {
                TestLogger.Instance.Warning(screenshotEx, "Failed to capture screenshot for {TestName}", testName);
            }

            RecordTestResult(testName, className, "Failed", ex, screenshotPath, testStart);
            TestLogger.Instance.Error(ex, "Test failed: {TestName}", testName);
            throw;
        }
        finally
        {
            try
            {
                await _browserSession.CleanupAfterTestAsync();
            }
            catch (Exception resetEx)
            {
                TestLogger.Instance.Warning(resetEx, "Post-test cleanup failed for {TestName}", testName);
            }
        }
    }

    private static void RecordTestResult(
        string testName,
        string className,
        string status,
        Exception? exception,
        string? screenshotPath,
        DateTime testStart)
    {
        TestResultCollector.Add(new TestCaseResult
        {
            TestName = testName,
            ClassName = className,
            Status = status,
            Duration = DateTime.UtcNow - testStart,
            ErrorMessage = exception?.Message,
            ScreenshotPath = screenshotPath
        });
    }
}
