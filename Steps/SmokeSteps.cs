using Reqnroll;
using UITestAutomation.Infrastructure.Logging;
using UITestAutomation.Models;
using UITestAutomation.Tests.Support;
using UITestAutomation.Validation;

namespace UITestAutomation.Steps;

[Binding]
public sealed class SmokeSteps
{
    // Standard desktop viewport (Full HD) used for the desktop pass.
    private const int DesktopWidth = 1920;
    private const int DesktopHeight = 1080;

    // Typical small-phone viewport (iPhone X class) used for the mobile pass.
    private const int MobileWidth = 375;
    private const int MobileHeight = 812;

    private readonly ScenarioState _state;

    // Validation reports are produced in the "When" steps and asserted in the matching "Then" steps.
    private PageValidationReport? _desktopReport;
    private PageValidationReport? _mobileReport;

    public SmokeSteps(ScenarioState state) => _state = state;

    [When("I validate the full page on desktop")]
    public async Task WhenIValidateTheFullPageOnDesktop()
    {
        await _state.Page.SetViewportSizeAsync(DesktopWidth, DesktopHeight);

        var validator = new ManageExpensesPageValidator(_state.Page);
        _desktopReport = await validator.ValidateFullPageAsync(includeMobileChecks: false, fastMode: true);
        LogValidationReport("Desktop", _desktopReport);
    }

    [Then("all desktop page checks pass")]
    public void ThenAllDesktopPageChecksPass()
    {
        Assert.That(_desktopReport, Is.Not.Null, "Desktop validation did not run before this check.");
        Assert.That(_desktopReport!.AllPassed, Is.True, _desktopReport.GetFailureSummary());
    }

    [When("I validate the full page on mobile")]
    public async Task WhenIValidateTheFullPageOnMobile()
    {
        await _state.Page.SetViewportSizeAsync(MobileWidth, MobileHeight);

        var validator = new ManageExpensesPageValidator(_state.Page);
        _mobileReport = await validator.ValidateFullPageAsync(includeMobileChecks: true, fastMode: true);
        LogValidationReport("Mobile", _mobileReport);
    }

    [Then("all mobile page checks pass")]
    public void ThenAllMobilePageChecksPass()
    {
        Assert.That(_mobileReport, Is.Not.Null, "Mobile validation did not run before this check.");
        Assert.That(_mobileReport!.AllPassed, Is.True, _mobileReport.GetFailureSummary());
    }

    private static void LogValidationReport(string viewport, PageValidationReport report)
    {
        TestLogger.Instance.Information(
            "{Viewport} validation completed. Total checks: {Count}, Passed: {Passed}, Failed: {Failed}",
            viewport,
            report.Checks.Count,
            report.Checks.Count(c => c.Passed),
            report.Failures.Count);

        foreach (var check in report.Failures)
        {
            TestLogger.Instance.Warning("[FAIL] [{Section}] {CheckName}: {Message}", check.Section, check.CheckName, check.Message);
        }
    }
}
