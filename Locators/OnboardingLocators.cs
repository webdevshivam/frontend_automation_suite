namespace UITestAutomation.Locators;

/// <summary>
/// HSA Bank onboarding / security prompts that can block navigation to Manage Expenses.
/// </summary>
public static class OnboardingLocators
{
    public static readonly string[] ScreenTextHints =
    [
        "Confirm your security details",
        "personal details",
        "Personal details",
        "complete your profile",
        "Complete your profile",
        "Tell us about yourself",
        "update your contact",
        "Update your contact",
        "verify your information",
        "security details",
        "We need a few details",
        "Get started"
    ];

    public static readonly string[] DismissButtonLabels =
    [
        "Remind me later",
        "Skip",
        "Not now",
        "Maybe later",
        "Later",
        "No thanks",
        "I'll do this later",
        "Do this later",
        "Close"
    ];

    public static readonly string[] OnboardingUrlFragments =
    [
        "onboarding",
        "security-details",
        "personal-info",
        "complete-profile",
        "welcome",
        "profile-setup",
        "account-setup"
    ];

    public static readonly string[] KnownExpenseModalIds =
    [
        ManageExpensesLocators.ExpenseEditModalId,
        ManageExpensesLocators.UploadReceiptModalId,
        "debitCardTransaction-modal"
    ];
}
