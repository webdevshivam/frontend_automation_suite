using Microsoft.Playwright;
using UITestAutomation.Configuration;
using UITestAutomation.Core.Browser;
using UITestAutomation.Core.Reporting;
using UITestAutomation.Infrastructure.Helpers;
using UITestAutomation.Infrastructure.Logging;

namespace UITestAutomation.Tests.Fixtures;

public sealed class SharedBrowserSession
{
    private BrowserManager? _browserManager;
    private string? _initializationError;

    public bool IsSessionReady => _initializationError is null;

    public IBrowserContext? Context { get; private set; }
    public IPage? Page { get; private set; }

    public async Task InitializeAsync()
    {
        TestLogger.Instance.Information("Starting shared browser session for Manage Expenses test suite.");

        try
        {
            await OpenBrowserAsync();
        }
        catch (Exception ex)
        {
            _initializationError = ex.Message;
            TestLogger.Instance.Error(ex, "Could not start browser session.");
            TestResultCollector.Add(new TestCaseResult
            {
                TestName = "Browser Session Setup",
                ClassName = "SharedBrowserSession",
                Status = "Failed",
                Duration = TimeSpan.Zero,
                ErrorMessage = ex.Message
            });
        }
    }

    /// <summary>
    /// Prepares the page before a test. Navigates only when needed; otherwise closes modals and resets filters.
    /// </summary>
    public async Task PrepareForTestAsync()
    {
        if (_initializationError is not null)
        {
            throw new InvalidOperationException(_initializationError);
        }

        if (Page is null || Page.IsClosed)
        {
            TestLogger.Instance.Warning("Browser page was closed. Reopening the test session.");
            await RecoverBrowserAsync();
            return;
        }

        var settings = ConfigurationProvider.Current;

        if (PageNavigationHelper.IsLoginPage(Page.Url) ||
            !Page.Url.Contains("myExpenses", StringComparison.OrdinalIgnoreCase))
        {
            await ModalCleanupHelper.EnsureManageExpensesReadyAsync(
                Page,
                settings.Application.DefaultNavigationTimeoutMs);
            return;
        }

        try
        {
            await ModalCleanupHelper.CloseAllAsync(Page);
        }
        catch (PlaywrightException ex) when (ex.Message.Contains("closed", StringComparison.OrdinalIgnoreCase))
        {
            TestLogger.Instance.Warning(ex, "Prepare failed because the browser closed. Reopening the test session.");
            await RecoverBrowserAsync();
        }
    }

    /// <summary>
    /// Light cleanup after a test — closes modals and clears filters without reloading the page.
    /// </summary>
    public async Task CleanupAfterTestAsync()
    {
        if (_initializationError is not null || Page is null || Page.IsClosed)
        {
            return;
        }

        try
        {
            await ModalCleanupHelper.CloseAllAsync(Page);
        }
        catch (PlaywrightException ex) when (ex.Message.Contains("closed", StringComparison.OrdinalIgnoreCase))
        {
            TestLogger.Instance.Warning(ex, "Post-test cleanup skipped because the browser was closed.");
        }
    }

    public async Task DisposeAsync()
    {
        TestLogger.Instance.Information("Closing shared browser session.");

        if (Page is not null && !Page.IsClosed)
        {
            await ModalCleanupHelper.CloseAllAsync(Page);
        }

        if (_browserManager is not null)
        {
            await _browserManager.DisposeAsync();
        }

        if (TestResultCollector.GetAll().Count > 0)
        {
            var reportPath = HtmlReportGenerator.Generate(TestResultCollector.GetAll());
            TestLogger.Instance.Information("HTML test report generated: {ReportPath}", reportPath);
        }
        else if (_initializationError is not null)
        {
            var reportPath = HtmlReportGenerator.Generate([
                new TestCaseResult
                {
                    TestName = "Browser Session Setup",
                    ClassName = "SharedBrowserSession",
                    Status = "Failed",
                    Duration = TimeSpan.Zero,
                    ErrorMessage = _initializationError
                }
            ]);
            TestLogger.Instance.Information("HTML test report generated: {ReportPath}", reportPath);
        }
    }

    private async Task OpenBrowserAsync()
    {
        var settings = ConfigurationProvider.Current;

        try
        {
            await TryOpenBrowserAsync(usePersistentProfileFallback: false);
            return;
        }
        catch (Exception ex) when (ManualLoginHelper.IsSessionExpiredError(ex))
        {
            if (!settings.Application.AutoRecoverSessionOnExpiry)
            {
                throw;
            }

            TestLogger.Instance.Warning("Saved session file is no longer valid.");

            if (settings.Browser.UsePersistentProfile)
            {
                TestLogger.Instance.Information("Trying Chrome automation profile before asking for login...");
                try
                {
                    await TryOpenBrowserAsync(usePersistentProfileFallback: true);
                    TestLogger.Instance.Information("Chrome profile still had a valid session — no login needed.");
                    return;
                }
                catch (Exception profileEx) when (ManualLoginHelper.IsSessionExpiredError(profileEx))
                {
                    TestLogger.Instance.Warning("Chrome profile session also expired.");
                }
            }

            await RecoverSessionViaManualLoginAsync();
        }
    }

    private async Task TryOpenBrowserAsync(bool usePersistentProfileFallback)
    {
        var manager = new BrowserManager();

        try
        {
            var (context, page) = usePersistentProfileFallback
                ? await manager.CreateContextAsync(ignoreStorageState: true)
                : await manager.CreateContextAsync();

            var settings = ConfigurationProvider.Current;
            await PageNavigationHelper.GotoManageExpensesAsync(
                page,
                settings.Application.ManageExpensesUrl,
                settings.Application.DefaultNavigationTimeoutMs);

            _browserManager = manager;
            Context = context;
            Page = page;
            _initializationError = null;

            TestLogger.Instance.Information("Shared browser ready on Manage Expenses.");
        }
        catch
        {
            await manager.DisposeAsync();
            throw;
        }
    }

    private async Task RecoverSessionViaManualLoginAsync()
    {
        var settings = ConfigurationProvider.Current;

        if (_browserManager is not null)
        {
            try
            {
                await _browserManager.DisposeAsync();
            }
            catch (Exception ex)
            {
                TestLogger.Instance.Warning(ex, "Error closing browser before session recovery.");
            }

            _browserManager = null;
            Context = null;
            Page = null;
        }

        ManualLoginHelper.LogLoginInstructions(settings.Application.ManualLoginWaitMinutes);

        var manager = new BrowserManager();
        var (context, page) = await manager.CreateLoginContextAsync();

        await PageNavigationHelper.GotoAsync(
            page,
            settings.Application.LoginUrl,
            settings.Application.DefaultNavigationTimeoutMs);

        var loginCompleted = await ManualLoginHelper.WaitForLoginAsync(
            page,
            settings.Application.ManualLoginWaitMinutes);

        if (!loginCompleted)
        {
            await manager.DisposeAsync();
            throw new InvalidOperationException(
                $"Login was not completed within {settings.Application.ManualLoginWaitMinutes} minutes. " +
                "Close Chrome and run the tests again when you are ready to log in.");
        }

        await SessionStorageHelper.SaveSessionAsync(context);

        await OnboardingDismissHelper.DismissIfPresentAsync(page);

        await PageNavigationHelper.GotoManageExpensesAsync(
            page,
            settings.Application.ManageExpensesUrl,
            settings.Application.DefaultNavigationTimeoutMs);

        await SessionStorageHelper.SaveSessionAsync(context);

        _browserManager = manager;
        Context = context;
        Page = page;
        _initializationError = null;

        TestLogger.Instance.Information("Session refreshed and saved. Continuing with tests.");
    }

    private async Task RecoverBrowserAsync()
    {
        if (_browserManager is not null)
        {
            try
            {
                await _browserManager.DisposeAsync();
            }
            catch (Exception ex)
            {
                TestLogger.Instance.Warning(ex, "Error while disposing the previous browser session.");
            }
        }

        await OpenBrowserAsync();
    }
}
