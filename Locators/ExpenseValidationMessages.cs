namespace UITestAutomation.Locators;

/// <summary>
/// Validation text shown by the HSA Bank Create expense modal.
/// Update these if the app changes copy — tests will fail and alert you.
/// </summary>
public static class ExpenseValidationMessages
{
    public const string AmountMinimum = "The eligible amount field must be $0.01 or more.";
    public const string MerchantRequired = "The name field is required.";
    public const string DateRequired = "The Date Of Service field is required";
}
