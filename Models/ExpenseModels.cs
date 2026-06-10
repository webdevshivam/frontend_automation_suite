namespace UITestAutomation.Models;

public sealed class ExpenseCardData
{
    public string Amount { get; init; } = string.Empty;
    public string Date { get; init; } = string.Empty;
    public string Merchant { get; init; } = string.Empty;
    public string Plan { get; init; } = string.Empty;
    public string Status { get; init; } = string.Empty;
    public string SourceType { get; init; } = string.Empty;
}

public sealed class ExpenseFormData
{
    public string Merchant { get; init; } = string.Empty;
    public string Amount { get; init; } = string.Empty;
    public string DateOfExpense { get; init; } = string.Empty;
    public string Recipient { get; init; } = string.Empty;
    public string Category { get; init; } = "Medical";
    public string ExpenseType { get; init; } = string.Empty;
    public string Comment { get; init; } = string.Empty;
    public bool PaySomeoneElse { get; init; }
}
