namespace UITestAutomation.Models;

public sealed class PageValidationCheck
{
    public required string Section { get; init; }
    public required string CheckName { get; init; }
    public bool Passed { get; init; }
    public string? Message { get; init; }
}

public sealed class PageValidationReport
{
    public List<PageValidationCheck> Checks { get; } = [];

    public bool AllPassed => Checks.All(c => c.Passed);

    public IReadOnlyList<PageValidationCheck> Failures => Checks.Where(c => !c.Passed).ToList();

    public void Add(string section, string checkName, bool passed, string? message = null)
    {
        Checks.Add(new PageValidationCheck
        {
            Section = section,
            CheckName = checkName,
            Passed = passed,
            Message = message
        });
    }

    public string GetFailureSummary()
    {
        if (AllPassed)
        {
            return string.Empty;
        }

        return string.Join(
            Environment.NewLine,
            Failures.Select(f => $"[{f.Section}] {f.CheckName}: {f.Message ?? "Failed"}"));
    }
}
