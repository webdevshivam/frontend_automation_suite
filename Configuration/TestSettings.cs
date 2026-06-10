namespace UITestAutomation.Configuration;

public sealed class TestSettings
{
    public string Environment { get; set; } = "Development";
    public BrowserSettings Browser { get; set; } = new();
    public RecordingSettings Recording { get; set; } = new();
    public ReportingSettings Reporting { get; set; } = new();
    public ApplicationSettings Application { get; set; } = new();
    public CredentialSettings Credentials { get; set; } = new();
}

public sealed class BrowserSettings
{
    public string Name { get; set; } = "chromium";
    public bool Headless { get; set; }
    public int SlowMo { get; set; }
    public int ViewportWidth { get; set; } = 1920;
    public int ViewportHeight { get; set; } = 1080;
    public int TimeoutMs { get; set; } = 30000;
    public bool UseStorageState { get; set; } = true;
    public string StorageStatePath { get; set; } = "TestResults/auth/hsabank-session.json";
    public bool UsePersistentProfile { get; set; } = true;
    public string UserDataDirectory { get; set; } = "TestResults/ChromeAutomationProfile";
    public string Channel { get; set; } = "chrome";
}

public sealed class RecordingSettings
{
    public bool VideoOnFailure { get; set; } = true;
    public bool ScreenshotOnFailure { get; set; } = true;
    public string VideoDirectory { get; set; } = "TestResults/Videos";
    public string ScreenshotDirectory { get; set; } = "TestResults/Screenshots";
}

public sealed class ReportingSettings
{
    public string HtmlReportDirectory { get; set; } = "TestResults/Reports";
    public string LogDirectory { get; set; } = "TestResults/Logs";
}

public sealed class ApplicationSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string LoginPath { get; set; } = "/#/auth/login?partner=15";
    public string ManageExpensesPath { get; set; } = string.Empty;
    public int DefaultNavigationTimeoutMs { get; set; } = 60000;
    public int ManualLoginWaitMinutes { get; set; } = 5;
    /// <summary>
    /// When true, expired sessions open Chrome for manual login instead of failing all tests immediately.
    /// </summary>
    public bool AutoRecoverSessionOnExpiry { get; set; } = true;

    public string LoginUrl => $"{BaseUrl.TrimEnd('/')}{LoginPath}";
    public string ManageExpensesUrl => $"{BaseUrl.TrimEnd('/')}{ManageExpensesPath}";
}

public sealed class CredentialSettings
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
