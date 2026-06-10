using System.Text;
using UITestAutomation.Configuration;
using UITestAutomation.Infrastructure.Helpers;

namespace UITestAutomation.Core.Reporting;

public static class HtmlReportGenerator
{
    private static readonly Dictionary<string, string> TestDescriptions = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Browser Session Setup"] = "Opens Chrome with the saved login session and navigates to Manage Expenses. If this fails, refresh your login first.",
        ["FullPage_AllViewports_AreFunctional"] = "Checks desktop and mobile Manage Expenses page in one run — header, balance, buttons, modals, filters, grid, and cards.",
        ["FullPage_Desktop_AllSectionsAreFunctional"] = "Checks the full Manage Expenses page on desktop in one pass — header, balance, buttons, modals, filters, grid, cards, and pagination.",
        ["FullPage_Mobile_AllSectionsAreFunctional"] = "Checks the full Manage Expenses page on mobile — layout, filters, cards, and mobile-specific controls.",
        ["ExpenseEditModal_AmountBelowMinimum_ShowsValidation"] = "Verifies that entering $0 in the amount field shows a validation error.",
        ["ExpenseEditModal_EmptyMerchant_AllowsSaveAttempt"] = "Verifies the Save button stays available when merchant is left empty but other fields are filled.",
        ["ExpenseEditModal_SelectDentalCategory_UpdatesSelection"] = "Verifies selecting Dental category highlights it in the Create expense modal.",
        ["Pagination_OnSinglePage_AllNavigationDisabled"] = "Verifies pagination buttons are disabled when all expenses fit on one page.",
        ["MoreActionsMenu_ClosesAfterSelection"] = "Verifies the More Actions menu closes after clicking Export all expenses.",
        ["ExpenseEditModal_NegativeAmount_ShowsMinimumValidation"] = "Wrong input: negative amount (-$10) must show the minimum amount validation error.",
        ["ExpenseEditModal_EmptyAmount_ShowsMinimumValidation"] = "Wrong input: empty amount becomes $0.00 and must show the minimum amount validation error.",
        ["ExpenseEditModal_NonNumericAmount_ShowsValidation"] = "Wrong input: letters in the amount field must be rejected with a validation error.",
        ["ExpenseEditModal_EmptyDate_ShowsRequiredValidation"] = "Wrong input: empty date must show 'The Date Of Service field is required'.",
        ["ExpenseEditModal_AllFieldsEmpty_ShowsValidationAndKeepsModalOpen"] = "Wrong input: saving with all fields empty must show errors and keep the modal open.",
        ["ExpenseEditModal_ZeroAmountAfterValidEntry_ShowsMinimumValidation"] = "Wrong input: changing a valid amount to $0 must show the minimum amount error.",
        ["FilterSearch_NonMatchingText_ShowsEmptyResultsWithoutError"] = "Wrong input: search text that matches nothing must not crash the page.",
        ["FilterSearch_SpecialCharacters_DoesNotBreakPage"] = "Wrong input: special characters in search must not break the page."
    };

    public static string Generate(IReadOnlyList<TestCaseResult> results)
    {
        var settings = ConfigurationProvider.Current.Reporting;
        var reportDirectory = PathResolver.Resolve(settings.HtmlReportDirectory);
        Directory.CreateDirectory(reportDirectory);

        var passed = results.Count(r => r.Status == "Passed");
        var failed = results.Count(r => r.Status == "Failed");
        var skipped = results.Count(r => r.Status == "Skipped");
        var total = results.Count;
        var passRate = total == 0 ? 0 : passed * 100.0 / total;
        var runTime = DateTime.Now;
        var environment = ConfigurationProvider.Current.Environment;

        var reportPath = Path.Combine(reportDirectory, "ManageExpenses-Test-Report.html");

        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"en\">");
        sb.AppendLine("<head>");
        sb.AppendLine("  <meta charset=\"utf-8\"/>");
        sb.AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\"/>");
        sb.AppendLine("  <title>Manage Expenses — Test Report</title>");
        sb.AppendLine("  <style>");
        sb.AppendLine("    :root { --green: #239d6b; --red: #c0392b; --teal: #3e5d57; --bg: #f4f7f6; --card: #ffffff; --border: #dde3e0; --muted: #5f6f6a; }");
        sb.AppendLine("    * { box-sizing: border-box; }");
        sb.AppendLine("    body { font-family: 'Segoe UI', system-ui, sans-serif; margin: 0; background: var(--bg); color: #1a2e28; line-height: 1.5; }");
        sb.AppendLine("    .wrap { max-width: 960px; margin: 0 auto; padding: 32px 20px 48px; }");
        sb.AppendLine("    header { background: var(--teal); color: #fff; padding: 28px 20px; border-radius: 12px 12px 0 0; }");
        sb.AppendLine("    header h1 { margin: 0 0 6px; font-size: 1.6rem; font-weight: 600; }");
        sb.AppendLine("    header p { margin: 0; opacity: 0.9; font-size: 0.95rem; }");
        sb.AppendLine("    .panel { background: var(--card); border: 1px solid var(--border); border-top: none; border-radius: 0 0 12px 12px; padding: 24px; margin-bottom: 24px; }");
        sb.AppendLine("    .stats { display: grid; grid-template-columns: repeat(auto-fit, minmax(130px, 1fr)); gap: 14px; margin-bottom: 20px; }");
        sb.AppendLine("    .stat { background: var(--bg); border-radius: 10px; padding: 16px; text-align: center; }");
        sb.AppendLine("    .stat strong { display: block; font-size: 1.75rem; margin-top: 4px; }");
        sb.AppendLine("    .stat label { font-size: 0.8rem; text-transform: uppercase; letter-spacing: 0.04em; color: var(--muted); }");
        sb.AppendLine("    .stat.pass strong { color: var(--green); }");
        sb.AppendLine("    .stat.fail strong { color: var(--red); }");
        sb.AppendLine("    .bar-wrap { background: #e8eeeb; border-radius: 999px; height: 12px; overflow: hidden; margin: 8px 0 4px; }");
        sb.AppendLine("    .bar { height: 100%; background: var(--green); border-radius: 999px; }");
        sb.AppendLine("    .bar.fail-heavy { background: linear-gradient(90deg, var(--green), var(--red)); }");
        sb.AppendLine("    .summary-text { color: var(--muted); font-size: 0.95rem; margin: 0; }");
        sb.AppendLine("    h2 { font-size: 1.1rem; color: var(--teal); margin: 0 0 14px; padding-bottom: 8px; border-bottom: 2px solid var(--border); }");
        sb.AppendLine("    .test-list { list-style: none; padding: 0; margin: 0; }");
        sb.AppendLine("    .test-item { border: 1px solid var(--border); border-radius: 10px; padding: 16px 18px; margin-bottom: 12px; background: #fff; }");
        sb.AppendLine("    .test-item.pass { border-left: 4px solid var(--green); }");
        sb.AppendLine("    .test-item.fail { border-left: 4px solid var(--red); background: #fffafa; }");
        sb.AppendLine("    .test-head { display: flex; flex-wrap: wrap; align-items: center; gap: 10px; margin-bottom: 6px; }");
        sb.AppendLine("    .test-name { font-weight: 600; font-size: 1rem; }");
        sb.AppendLine("    .badge { font-size: 0.75rem; font-weight: 600; padding: 3px 10px; border-radius: 999px; text-transform: uppercase; letter-spacing: 0.03em; }");
        sb.AppendLine("    .badge.pass { background: #e6f5ee; color: var(--green); }");
        sb.AppendLine("    .badge.fail { background: #fdecea; color: var(--red); }");
        sb.AppendLine("    .duration { color: var(--muted); font-size: 0.85rem; margin-left: auto; }");
        sb.AppendLine("    .desc { color: var(--muted); font-size: 0.92rem; margin: 0 0 8px; }");
        sb.AppendLine("    .class-name { font-size: 0.8rem; color: #8a9a94; }");
        sb.AppendLine("    .error { background: #fdecea; border-radius: 8px; padding: 12px 14px; font-size: 0.88rem; color: #7b241c; margin-top: 10px; white-space: pre-wrap; word-break: break-word; }");
        sb.AppendLine("    .error strong { display: block; margin-bottom: 4px; }");
        sb.AppendLine("    .screenshot { margin-top: 12px; font-size: 0.88rem; }");
        sb.AppendLine("    .screenshot a { color: var(--teal); font-weight: 600; }");
        sb.AppendLine("    .screenshot img { display: block; max-width: 100%; margin-top: 10px; border-radius: 8px; border: 1px solid var(--border); box-shadow: 0 2px 8px rgba(0,0,0,.08); cursor: zoom-in; }");
        sb.AppendLine("    .screenshot-missing { color: var(--muted); font-style: italic; }");
        sb.AppendLine("    .empty { color: var(--muted); font-style: italic; padding: 8px 0; }");
        sb.AppendLine("    footer { text-align: center; color: var(--muted); font-size: 0.82rem; margin-top: 8px; }");
        sb.AppendLine("  </style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");
        sb.AppendLine("  <div class=\"wrap\">");
        sb.AppendLine("    <header>");
        sb.AppendLine("      <h1>Manage Expenses — Test Report</h1>");
        sb.AppendLine($"      <p>HSA Bank UI Automation &nbsp;|&nbsp; {Escape(runTime.ToString("dddd, MMMM d, yyyy h:mm tt"))} &nbsp;|&nbsp; {Escape(environment)}</p>");
        sb.AppendLine("    </header>");
        sb.AppendLine("    <div class=\"panel\">");
        sb.AppendLine("      <div class=\"stats\">");
        sb.AppendLine($"        <div class=\"stat\"><label>Total Tests</label><strong>{total}</strong></div>");
        sb.AppendLine($"        <div class=\"stat pass\"><label>Passed</label><strong>{passed}</strong></div>");
        sb.AppendLine($"        <div class=\"stat fail\"><label>Failed</label><strong>{failed}</strong></div>");
        sb.AppendLine($"        <div class=\"stat\"><label>Skipped</label><strong>{skipped}</strong></div>");
        sb.AppendLine("      </div>");
        sb.AppendLine($"      <div class=\"bar-wrap\"><div class=\"bar{(failed > 0 ? " fail-heavy" : "")}\" style=\"width:{passRate:F0}%\"></div></div>");
        sb.AppendLine($"      <p class=\"summary-text\">Pass rate: <strong>{passRate:F0}%</strong> — {GetOverallSummary(passed, failed, total)}</p>");
        sb.AppendLine("    </div>");

        AppendTestSection(sb, reportDirectory, "Passed Tests", results.Where(r => r.Status == "Passed").OrderBy(r => r.ClassName).ThenBy(r => r.TestName), "pass");
        AppendTestSection(sb, reportDirectory, "Failed Tests", results.Where(r => r.Status == "Failed").OrderBy(r => r.ClassName).ThenBy(r => r.TestName), "fail");

        sb.AppendLine("    <footer>One shared browser session was used. Modals and filters are reset between tests.</footer>");
        sb.AppendLine("  </div>");
        sb.AppendLine("</body>");
        sb.AppendLine("</html>");

        File.WriteAllText(reportPath, sb.ToString());
        return reportPath;
    }

    private static void AppendTestSection(StringBuilder sb, string reportDirectory, string title, IEnumerable<TestCaseResult> tests, string cssClass)
    {
        var list = tests.ToList();
        sb.AppendLine("    <div class=\"panel\">");
        sb.AppendLine($"      <h2>{Escape(title)} ({list.Count})</h2>");

        if (list.Count == 0)
        {
            sb.AppendLine("      <p class=\"empty\">None</p>");
        }
        else
        {
            sb.AppendLine("      <ul class=\"test-list\">");
            foreach (var result in list)
            {
                var description = TestDescriptions.TryGetValue(result.TestName, out var desc)
                    ? desc
                    : "Automated UI check on the Manage Expenses page.";

                sb.AppendLine($"        <li class=\"test-item {cssClass}\">");
                sb.AppendLine("          <div class=\"test-head\">");
                sb.AppendLine($"            <span class=\"test-name\">{Escape(FormatTestName(result.TestName))}</span>");
                sb.AppendLine($"            <span class=\"badge {cssClass}\">{Escape(result.Status)}</span>");
                sb.AppendLine($"            <span class=\"duration\">{result.Duration.TotalSeconds:F1}s</span>");
                sb.AppendLine("          </div>");
                sb.AppendLine($"          <p class=\"desc\">{Escape(description)}</p>");
                sb.AppendLine($"          <div class=\"class-name\">{Escape(result.ClassName)}</div>");

                if (cssClass == "fail" && !string.IsNullOrWhiteSpace(result.ErrorMessage))
                {
                    sb.AppendLine("          <div class=\"error\">");
                    sb.AppendLine("            <strong>What went wrong</strong>");
                    sb.AppendLine($"            {Escape(result.ErrorMessage)}");
                    sb.AppendLine("          </div>");
                }

                AppendScreenshotHtml(sb, result.ScreenshotPath, reportDirectory);

                sb.AppendLine("        </li>");
            }
            sb.AppendLine("      </ul>");
        }

        sb.AppendLine("    </div>");
    }

    private static void AppendScreenshotHtml(StringBuilder sb, string? screenshotPath, string reportDirectory)
    {
        if (string.IsNullOrWhiteSpace(screenshotPath))
        {
            return;
        }

        var resolvedPath = ResolveScreenshotPath(screenshotPath);
        var fileName = Path.GetFileName(resolvedPath);

        if (!File.Exists(resolvedPath))
        {
            sb.AppendLine("          <div class=\"screenshot screenshot-missing\">");
            sb.AppendLine($"            Screenshot not found: {Escape(fileName)}");
            sb.AppendLine("          </div>");
            return;
        }

        var relativePath = Path.GetRelativePath(reportDirectory, resolvedPath).Replace('\\', '/');

        sb.AppendLine("          <div class=\"screenshot\">");
        sb.AppendLine("            <strong>Screenshot</strong><br/>");
        sb.AppendLine($"            <a href=\"{Escape(relativePath)}\" target=\"_blank\">{Escape(fileName)} — open full size</a>");
        sb.AppendLine($"            <a href=\"{Escape(relativePath)}\" target=\"_blank\">");
        sb.AppendLine($"              <img src=\"{Escape(relativePath)}\" alt=\"Failure screenshot\" loading=\"lazy\" />");
        sb.AppendLine("            </a>");
        sb.AppendLine("          </div>");
    }

    private static string ResolveScreenshotPath(string screenshotPath)
    {
        if (Path.IsPathRooted(screenshotPath) && File.Exists(screenshotPath))
        {
            return Path.GetFullPath(screenshotPath);
        }

        var fromProjectRoot = PathResolver.Resolve(screenshotPath);
        if (File.Exists(fromProjectRoot))
        {
            return fromProjectRoot;
        }

        return Path.GetFullPath(screenshotPath);
    }

    private static string GetOverallSummary(int passed, int failed, int total)
    {
        if (total == 0)
        {
            return "No tests were executed.";
        }

        if (failed == 0)
        {
            return "All tests passed. The page behaved as expected.";
        }

        if (passed == 0)
        {
            return "All tests failed. Check login session and browser window.";
        }

        return $"{failed} test(s) need attention. See details below.";
    }

    private static string FormatTestName(string testName) =>
        testName.Replace('_', ' ');

    private static string Escape(string value) =>
        value.Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;").Replace("\"", "&quot;");
}
