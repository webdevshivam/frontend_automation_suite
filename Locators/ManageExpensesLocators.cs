namespace UITestAutomation.Locators;

public static class ManageExpensesLocators
{
    public const string NavManageExpenses = "nav-expense-management";

    public const string BtnAddExpense = "btn-add-expense-manage-expenses-page";
    public const string BtnUploadReceipts = "btn-upload-receipts-manage-expenses-page";

    public const string ExpenseCategoryMedical = "expense-category-medical";
    public const string ExpenseCategoryDental = "expense-category-dental";
    public const string ExpenseCategoryVision = "expense-category-vision";
    public const string ExpenseCategoryPharmacy = "expense-category-pharmacy";
    public const string DdlExpenseType = "ddl-expense-type";
    public const string DdlExpenseSubType = "ddl-expense-sub-type";
    public const string HdnAllowHsaPlans = "hdn-allow-hsa-plans";

    public const string ExpenseEditModalId = "expenseEdit-modal";
    public const string UploadReceiptModalId = "evidence-shoebox-modal";
    public const string PageNumberInputId = "page-number";
    public const string AmountInputId = "amount";
    public const string DateOfServiceInputId = "dateOfService";
    public const string CommentTextAreaId = "comment";
    public const string FileInputId = "file";
    public const string AgreedToTermsCheckboxId = "agreedToTerms";
    public const string PayTypeReimburseSelfRadioId = "payTypeRadios_BV_option_0";
    public const string PayTypePaySomeoneElseRadioId = "payTypeRadios_BV_option_1";

    public const string ExpenseGridHeaderContainer = ".managed-expense-columns";
    public const string ExpenseColumnHeader = ".managed-expense-column-header";
    public const string ExpenseCardItem = ".expense-item.clickable";
    public const string ExpenseCardAmount = ".expense-item .amount";
    public const string ExpenseCardStatusPill = ".expense-item .pill .small";
    public const string ExpenseListContainer = ".managed-expense-list, .expense-list, [role='main'] .expense-item";

    public static class Roles
    {
        public const string MainRegion = "[role='main']";
        public const string MoreActionsMenu = "menu";
    }

    public static class Text
    {
        public const string PageTitle = "Manage Expenses";
        public const string AvailableBalanceHeading = "Available Account Balance";
        public const string AddExpenseButton = "Add Expense/Pay Provider";
        public const string UploadReceiptsButton = "Upload Receipts";
        public const string MoreActionsButton = "More Actions";
        public const string ExportAllExpenses = "Export all expenses";
        public const string FiltersButton = "Filters";
        public const string HideFiltersButton = "Hide Filters";
        public const string SelectCategoryButton = "Select a category";
        public const string SelectDateRangeButton = "Select a date range";
        public const string SearchPlaceholder = "Type to search...";
        public const string CreateExpenseModalTitle = "Create expense";
        public const string EditExpenseModalTitle = "Edit expense";
        public const string ReviewSubmittedExpenseModalTitle = "Review submitted expense";
        public const string PageDescriptionPrimary = "Your benefit account expenses are detailed below";
        public const string PageDescriptionSecondary = "You can make a payment to a provider, reimburse yourself or save an expense for later.";
        public const string UploadedReceiptsModalTitle = "Uploaded receipts";
        public const string SaveExpenseButton = "Save Expense";
        public const string SubmitButton = "Submit";
        public const string CancelButton = "Cancel";
        public const string CloseButton = "Close";
        public const string CreateExpenseFromReceiptsButton = "Create Expense";
    }

    public static class FilterCategories
    {
        public const string All = "All";
        public const string Medical = "Medical";
        public const string Vision = "Vision";
        public const string Pharmacy = "Pharmacy";
    }

    public static class FilterDateRanges
    {
        public const string All = "All";
        public const string Last12Months = "Last 12 months";
        public const string Year2026 = "2026";
        public const string Year2025 = "2025";
        public const string Year2024 = "2024";
    }

    public static class FilterSortOptions
    {
        public const string AmountLowToHigh = "Amount ($ to $$$)";
        public const string AmountHighToLow = "Amount ($$$ to $)";
        public const string DateOldToNew = "Date (Old to New)";
        public const string DateNewToOld = "Date (New to Old)";
        public const string MerchantAToZ = "Merchant/Provider (A to Z)";
        public const string MerchantZToA = "Merchant/Provider (Z to A)";
        public const string PlanNameAToZ = "Plan Name (A to Z)";
        public const string PlanNameZToA = "Plan Name (Z to A)";
        public const string StatusAToZ = "Status (A to Z)";
        public const string StatusZToA = "Status (Z to A)";
    }

    public static class GridColumns
    {
        public const string Source = "Source";
        public const string Amount = "Amount";
        public const string DateOfExpense = "Date of expense";
        public const string MerchantProvider = "Merchant/provider";
        public const string PlanName = "Plan name";
        public const string Status = "Status";
    }
}
