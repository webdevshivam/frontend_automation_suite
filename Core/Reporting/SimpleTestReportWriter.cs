using System.Text;
using UITestAutomation.Configuration;
using UITestAutomation.Infrastructure.Helpers;

namespace UITestAutomation.Core.Reporting;

public static class SimpleTestReportWriter
{
    public static string Generate(IReadOnlyList<TestCaseResult> results)
    {
        var settings = ConfigurationProvider.Current.Reporting;
        var reportDirectory = PathResolver.Resolve(settings.LogDirectory);
        Directory.CreateDirectory(reportDirectory);

        var passed = results.Count(r => r.Status == "Passed");
        var failed = results.Count(r => r.Status == "Failed");
        var total = results.Count;
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        var reportPath = Path.Combine(reportDirectory, "ManageExpenses-Test-Summary.md");
        var timestampedPath = Path.Combine(reportDirectory, $"ManageExpenses-Test-Summary-{DateTime.Now:yyyyMMdd_HHmmss}.md");

        var sb = new StringBuilder();
        sb.AppendLine("# Manage Expenses Test Summary");
        sb.AppendLine();
        sb.AppendLine($"**Run date:** {timestamp}");
        sb.AppendLine($"**Environment:** {ConfigurationProvider.Current.Environment}");
        sb.AppendLine($"**Page tested:** HSA Bank → Manage Expenses");
        sb.AppendLine();
        sb.AppendLine("## Overall Result");
        sb.AppendLine();
        sb.AppendLine($"- **Total tests:** {total}");
        sb.AppendLine($"- **Passed:** {passed}");
        sb.AppendLine($"- **Failed:** {failed}");
        sb.AppendLine($"- **Pass rate:** {(total == 0 ? 0 : passed * 100.0 / total):F0}%");
        sb.AppendLine();

        if (failed == 0)
        {
            sb.AppendLine("All tests passed. The Manage Expenses page, buttons, modals, filters, and expense list behaved as expected.");
        }
        else
        {
            sb.AppendLine("Some tests failed. See the details below for what did not work and why.");
        }

        sb.AppendLine();
        sb.AppendLine("## What We Tested");
        sb.AppendLine();
        sb.AppendLine("1. **Full page smoke (desktop + mobile)** — header, balance, buttons, modals, filters, grid, cards, pagination in one pass each");
        sb.AppendLine("2. **Edge cases** — form validation, category selection, pagination disabled state, menu close behavior");
        sb.AppendLine();

        sb.AppendLine("## Passed Tests");
        sb.AppendLine();
        foreach (var result in results.Where(r => r.Status == "Passed").OrderBy(r => r.ClassName).ThenBy(r => r.TestName))
        {
            sb.AppendLine($"- **{result.TestName}** ({result.ClassName}) — {result.Duration.TotalSeconds:F1}s");
        }

        sb.AppendLine();
        sb.AppendLine("## Failed Tests");
        sb.AppendLine();
        var failures = results.Where(r => r.Status == "Failed").OrderBy(r => r.ClassName).ThenBy(r => r.TestName).ToList();
        if (failures.Count == 0)
        {
            sb.AppendLine("- None");
        }
        else
        {
            foreach (var result in failures)
            {
                sb.AppendLine($"### {result.TestName}");
                sb.AppendLine();
                sb.AppendLine($"- **Test class:** {result.ClassName}");
                sb.AppendLine($"- **Duration:** {result.Duration.TotalSeconds:F1}s");
                sb.AppendLine($"- **What went wrong:** {result.ErrorMessage ?? "Unknown error"}");
                if (!string.IsNullOrWhiteSpace(result.ScreenshotPath))
                {
                    sb.AppendLine($"- **Screenshot:** {result.ScreenshotPath}");
                }
                sb.AppendLine();
            }
        }

        sb.AppendLine("## Notes");
        sb.AppendLine();
        sb.AppendLine("- Tests use one shared Chrome session to avoid opening many browser windows.");
        sb.AppendLine("- After each test, modals are closed and filters are reset so the next test starts clean.");
        sb.AppendLine("- If expense list tests fail with \"no expense rows\", check that filters are cleared and your login session is valid.");

        File.WriteAllText(reportPath, sb.ToString());
        File.WriteAllText(timestampedPath, sb.ToString());
        return reportPath;
    }
}
