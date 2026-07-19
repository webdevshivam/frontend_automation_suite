using Microsoft.Playwright;
using UITestAutomation.Configuration;
using UITestAutomation.Infrastructure.Helpers;
using UITestAutomation.Infrastructure.Logging;

namespace UITestAutomation.Core.Browser;

public sealed class BrowserManager : IAsyncDisposable
{
    private readonly TestSettings _settings;
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IBrowserContext? _persistentContext;

    public BrowserManager() => _settings = ConfigurationProvider.Current;

    public async Task<(IBrowserContext Context, IPage Page)> CreateContextAsync(
        string? testName = null,
        bool ignoreStorageState = false)
    {
        _playwright ??= await Playwright.CreateAsync();

        if (!ignoreStorageState &&
            _settings.Browser.UseStorageState &&
            SessionStorageHelper.SessionFileExists())
        {
            TestLogger.Instance.Information("Loading saved login session from file.");
            return await CreateContextWithStorageStateAsync();
        }

        if (_settings.Browser.UsePersistentProfile)
        {
            return await CreatePersistentContextAsync();
        }

        return await CreateEphemeralContextAsync();
    }

    public async Task<(IBrowserContext Context, IPage Page)> CreateLoginContextAsync()
    {
        _playwright ??= await Playwright.CreateAsync();
        TestLogger.Instance.Information("Opening visible Chrome window for manual login (Headless is always off for login).");
        return await CreatePersistentContextAsync(forManualLogin: true);
    }

    private async Task<(IBrowserContext Context, IPage Page)> CreateContextWithStorageStateAsync()
    {
        _browser ??= await LaunchBrowserAsync();
        var storageStatePath = SessionStorageHelper.GetStorageStatePath();

        var contextOptions = BuildContextOptions();
        contextOptions.StorageStatePath = storageStatePath;

        var context = await _browser.NewContextAsync(contextOptions);
        ApplyContextDefaults(context);

        var page = await context.NewPageAsync();
        await OnboardingDismissHelper.RegisterAutoDismissHandlersAsync(page);
        TestLogger.Instance.Information("Browser started with saved session: {Path}", storageStatePath);
        return (context, page);
    }

    private async Task<(IBrowserContext Context, IPage Page)> CreatePersistentContextAsync(bool forManualLogin = false)
    {
        var userDataDir = ResolveUserDataDirectory();
        Directory.CreateDirectory(userDataDir);

        TestLogger.Instance.Information(
            "Launching Chrome with persistent profile at: {UserDataDir}",
            userDataDir);

        var options = new BrowserTypeLaunchPersistentContextOptions
        {
            Headless = forManualLogin ? false : _settings.Browser.Headless,
            SlowMo = _settings.Browser.SlowMo,
            Channel = string.IsNullOrWhiteSpace(_settings.Browser.Channel) ? null : _settings.Browser.Channel,
            ViewportSize = new ViewportSize
            {
                Width = _settings.Browser.ViewportWidth,
                Height = _settings.Browser.ViewportHeight
            }
        };

        ApplyVideoOptions(options);

        _persistentContext = await _playwright!.Chromium.LaunchPersistentContextAsync(userDataDir, options);
        ApplyContextDefaults(_persistentContext);

        var page = _persistentContext.Pages.FirstOrDefault() ?? await _persistentContext.NewPageAsync();
        await OnboardingDismissHelper.RegisterAutoDismissHandlersAsync(page);
        return (_persistentContext, page);
    }

    private async Task<(IBrowserContext Context, IPage Page)> CreateEphemeralContextAsync()
    {
        _browser ??= await LaunchBrowserAsync();

        var context = await _browser.NewContextAsync(BuildContextOptions());
        ApplyContextDefaults(context);

        var page = await context.NewPageAsync();
        await OnboardingDismissHelper.RegisterAutoDismissHandlersAsync(page);
        return (context, page);
    }

    private BrowserNewContextOptions BuildContextOptions()
    {
        var options = new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize
            {
                Width = _settings.Browser.ViewportWidth,
                Height = _settings.Browser.ViewportHeight
            }
        };

        if (_settings.Recording.VideoOnFailure)
        {
            var videoDir = PathResolver.Resolve(_settings.Recording.VideoDirectory);
            Directory.CreateDirectory(videoDir);
            options.RecordVideoDir = videoDir;
            options.RecordVideoSize = new RecordVideoSize
            {
                Width = _settings.Browser.ViewportWidth,
                Height = _settings.Browser.ViewportHeight
            };
        }

        return options;
    }

    private void ApplyVideoOptions(BrowserTypeLaunchPersistentContextOptions options)
    {
        if (!_settings.Recording.VideoOnFailure)
        {
            return;
        }

        Directory.CreateDirectory(PathResolver.Resolve(_settings.Recording.VideoDirectory));
        options.RecordVideoDir = _settings.Recording.VideoDirectory;
        options.RecordVideoSize = new RecordVideoSize
        {
            Width = _settings.Browser.ViewportWidth,
            Height = _settings.Browser.ViewportHeight
        };
    }

    private void ApplyContextDefaults(IBrowserContext context)
    {
        context.SetDefaultTimeout(_settings.Browser.TimeoutMs);
        context.SetDefaultNavigationTimeout(_settings.Application.DefaultNavigationTimeoutMs);
    }

    private string ResolveUserDataDirectory() =>
        PathResolver.Resolve(_settings.Browser.UserDataDirectory);

    private async Task<IBrowser> LaunchBrowserAsync()
    {
        var launchOptions = new BrowserTypeLaunchOptions
        {
            Headless = _settings.Browser.Headless,
            SlowMo = _settings.Browser.SlowMo,
            Channel = string.IsNullOrWhiteSpace(_settings.Browser.Channel) ? null : _settings.Browser.Channel
        };

        return _settings.Browser.Name.ToLowerInvariant() switch
        {
            "firefox" => await _playwright!.Firefox.LaunchAsync(launchOptions),
            "webkit" => await _playwright!.Webkit.LaunchAsync(launchOptions),
            _ => await _playwright!.Chromium.LaunchAsync(launchOptions)
        };
    }

    public async ValueTask DisposeAsync()
    {
        if (_persistentContext is not null)
        {
            await _persistentContext.CloseAsync();
        }
        else if (_browser is not null)
        {
            await _browser.DisposeAsync();
        }

        _playwright?.Dispose();
    }
}
