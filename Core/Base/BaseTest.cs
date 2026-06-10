using Microsoft.Playwright;
using UITestAutomation.Core.Browser;
using UITestAutomation.Core.Reporting;
using UITestAutomation.Infrastructure.Helpers;
using UITestAutomation.Infrastructure.Logging;

namespace UITestAutomation.Core.Base;

public abstract class BaseTest : IAsyncLifetime
{
    protected BrowserManager BrowserManager { get; private set; } = null!;
    protected IBrowserContext Context { get; private set; } = null!;
    protected IPage Page { get; private set; } = null!;
    protected string? ScreenshotPath { get; private set; }
    protected string? VideoPath { get; private set; }

    private readonly DateTime _testStart = DateTime.UtcNow;

    public virtual Task InitializeAsync()
    {
        BrowserManager = new BrowserManager();
        return Task.CompletedTask;
    }

    protected async Task SetupBrowserAsync(string testName)
    {
        (Context, Page) = await BrowserManager.CreateContextAsync(testName);
        TestLogger.Instance.Information("Browser initialized for test: {TestName}", testName);
    }

    protected async Task SetupBrowserForLoginAsync(string testName)
    {
        (Context, Page) = await BrowserManager.CreateLoginContextAsync();
        TestLogger.Instance.Information("Fresh browser initialized for manual login: {TestName}", testName);
    }

    protected async Task RecordFailureArtifactsAsync(string testName)
    {
        try
        {
            ScreenshotPath = await ScreenshotHelper.CaptureAsync(Page, testName);
        }
        catch (Exception ex)
        {
            TestLogger.Instance.Warning(ex, "Failed to capture screenshot for {TestName}", testName);
        }
    }

    protected void RecordTestResult(string testName, string className, string status, Exception? exception = null)
    {
        TestResultCollector.Add(new TestCaseResult
        {
            TestName = testName,
            ClassName = className,
            Status = status,
            Duration = DateTime.UtcNow - _testStart,
            ErrorMessage = exception?.Message,
            ScreenshotPath = ScreenshotPath,
            VideoPath = VideoPath
        });
    }

    public virtual async Task DisposeAsync()
    {
        if (Context is not null)
        {
            try
            {
                if (Context.Pages.Count > 0)
                {
                    var video = Page.Video;
                    await Context.CloseAsync();
                    if (video is not null)
                    {
                        VideoPath = await video.PathAsync();
                    }
                }
                else
                {
                    await Context.CloseAsync();
                }
            }
            catch (Exception ex)
            {
                TestLogger.Instance.Warning(ex, "Error closing browser context");
            }
        }

        if (BrowserManager is not null)
        {
            await BrowserManager.DisposeAsync();
        }
    }
}
