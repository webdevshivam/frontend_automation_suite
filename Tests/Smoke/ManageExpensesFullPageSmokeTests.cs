using UITestAutomation.Infrastructure.Logging;
using UITestAutomation.Tests.Fixtures;
using UITestAutomation.Validation;

namespace UITestAutomation.Tests.ManageExpenses.Smoke;

/// <summary>
/// One test that validates desktop and mobile in a single browser session (faster than two separate tests).
/// </summary>
[Category("ManageExpenses")]
public sealed class ManageExpensesFullPageSmokeTests : ManageExpensesTestBase
{
    [Test]
    public async Task FullPage_AllViewports_AreFunctional()
    {
        await RunTestAsync(nameof(FullPage_AllViewports_AreFunctional), async () =>
        {
            var validator = new ManageExpensesPageValidator(Page);

            await Page.SetViewportSizeAsync(1920, 1080);
            var desktopReport = await validator.ValidateFullPageAsync(includeMobileChecks: false, fastMode: true);
            LogValidationReport("Desktop", desktopReport);
            Assert.That(desktopReport.AllPassed, Is.True, desktopReport.GetFailureSummary());

            await Page.SetViewportSizeAsync(375, 812);
            var mobileReport = await validator.ValidateFullPageAsync(includeMobileChecks: true, fastMode: true);
            LogValidationReport("Mobile", mobileReport);
            Assert.That(mobileReport.AllPassed, Is.True, mobileReport.GetFailureSummary());
        });
    }

    private static void LogValidationReport(string viewport, Models.PageValidationReport report)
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
