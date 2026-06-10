namespace UITestAutomation.Core.Reporting;

public sealed class TestCaseResult
{
    public required string TestName { get; init; }
    public required string ClassName { get; init; }
    public required string Status { get; init; }
    public TimeSpan Duration { get; init; }
    public string? ErrorMessage { get; init; }
    public string? ScreenshotPath { get; init; }
    public string? VideoPath { get; init; }
    public DateTime ExecutedAtUtc { get; init; } = DateTime.UtcNow;
}

public static class TestResultCollector
{
    private static readonly List<TestCaseResult> Results = [];
    private static readonly object Lock = new();

    public static void Add(TestCaseResult result)
    {
        lock (Lock)
        {
            Results.Add(result);
        }
    }

    public static IReadOnlyList<TestCaseResult> GetAll()
    {
        lock (Lock)
        {
            return Results.ToList();
        }
    }

    public static void Clear()
    {
        lock (Lock)
        {
            Results.Clear();
        }
    }
}
