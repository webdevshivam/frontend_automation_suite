using Microsoft.Playwright;
using UITestAutomation.Core.Base;
using UITestAutomation.Locators;
using UITestAutomation.Models;

namespace UITestAutomation.PageObjects.ExpenseManagement;

public sealed class ExpenseEditModalPage : BasePage
{
    public ExpenseEditModalPage(IPage page) : base(page) { }

    public ILocator Modal => Page.Locator($"#{ManageExpensesLocators.ExpenseEditModalId}");
    public ILocator ModalTitle => Modal.GetByRole(AriaRole.Heading).First;
    public ILocator CloseHeaderButton => Modal.Locator("button.close[aria-label='Close']");
    public ILocator CloseFooterButton => Modal.Locator("button.btn").Filter(new LocatorFilterOptions
    {
        HasText = ManageExpensesLocators.Text.CloseButton
    });

    public ILocator MerchantSearchInput => Modal.GetByRole(AriaRole.Searchbox, new LocatorGetByRoleOptions { Name = "Search your providers" });
    public ILocator AmountInput => Modal.Locator($"#{ManageExpensesLocators.AmountInputId}");
    public ILocator DateOfExpenseInput => Modal.Locator($"#{ManageExpensesLocators.DateOfServiceInputId}");
    public ILocator RecipientDropdownToggle => Modal.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = "Chhavi Goyal" }).Or(
        Modal.Locator("[data-vv-name='recipient'] .dropdown-toggle"));
    public ILocator CommentTextArea => Modal.Locator($"#{ManageExpensesLocators.CommentTextAreaId}");
    public ILocator FileInput => Modal.Locator($"#{ManageExpensesLocators.FileInputId}");

    public ILocator MedicalCategory => Modal.Locator($"[data-cy='{ManageExpensesLocators.ExpenseCategoryMedical}']");
    public ILocator DentalCategory => Modal.Locator($"[data-cy='{ManageExpensesLocators.ExpenseCategoryDental}']");
    public ILocator VisionCategory => Modal.Locator($"[data-cy='{ManageExpensesLocators.ExpenseCategoryVision}']");
    public ILocator PharmacyCategory => Modal.Locator($"[data-cy='{ManageExpensesLocators.ExpenseCategoryPharmacy}']");
    public ILocator ExpenseTypeDropdown => Modal.Locator($"[data-cy='{ManageExpensesLocators.DdlExpenseType}'] .dropdown-toggle");
    public ILocator ExpenseSubTypeDropdown => Modal.Locator($"[data-cy='{ManageExpensesLocators.DdlExpenseSubType}'] .dropdown-toggle");

    public ILocator ReimburseSelfRadio => Modal.Locator($"#{ManageExpensesLocators.PayTypeReimburseSelfRadioId}");
    public ILocator PaySomeoneElseRadio => Modal.Locator($"#{ManageExpensesLocators.PayTypePaySomeoneElseRadioId}");

    public ILocator CancelButton => Modal.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = ManageExpensesLocators.Text.CancelButton });
    public ILocator SaveExpenseButton => Modal.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = ManageExpensesLocators.Text.SaveExpenseButton });
    public ILocator SubmitButton => Modal.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = ManageExpensesLocators.Text.SubmitButton, Exact = true });

    public ILocator AgreedToTermsCheckbox => Modal.Locator($"#{ManageExpensesLocators.AgreedToTermsCheckboxId}");
    public ILocator ConfirmationSubmitButton => Modal.Locator(".expense-confirmation-container").GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = ManageExpensesLocators.Text.SubmitButton });

    public ILocator ValidationErrors => Modal.Locator(".text-danger, .invalid-feedback");

    public async Task WaitForOpenAsync() =>
        await Modal.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible, Timeout = 15000 });

    public async Task<bool> IsOpenAsync() => await Modal.IsVisibleAsync();

    public async Task<string> GetModalTitleAsync() => (await ModalTitle.InnerTextAsync()).Trim();

    public static bool IsCreateMode(string title) =>
        title.Equals(ManageExpensesLocators.Text.CreateExpenseModalTitle, StringComparison.OrdinalIgnoreCase);

    public static bool IsEditMode(string title) =>
        title.Equals(ManageExpensesLocators.Text.EditExpenseModalTitle, StringComparison.OrdinalIgnoreCase);

    public static bool IsReviewMode(string title) =>
        title.Contains(ManageExpensesLocators.Text.ReviewSubmittedExpenseModalTitle, StringComparison.OrdinalIgnoreCase);

    public static bool IsKnownModalTitle(string title) =>
        IsCreateMode(title) || IsEditMode(title) || IsReviewMode(title);

    public ILocator MerchantTypeaheadSuggestions => Modal.Locator(
        ".aa-dropdown-menu .aa-suggestion, .aa-dropdown-menu [role='option'], [role='listbox'] [role='option']");

    public async Task CloseAsync()
    {
        if (!await IsOpenAsync())
        {
            return;
        }

        if (await CancelButton.IsVisibleAsync())
        {
            await CancelButton.ClickAsync();
        }
        else if (await CloseFooterButton.IsVisibleAsync())
        {
            await CloseFooterButton.ClickAsync();
        }
        else if (await CloseHeaderButton.IsVisibleAsync())
        {
            await CloseHeaderButton.ClickAsync();
        }

        await Modal.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Hidden,
            Timeout = 15000
        });
    }

    public async Task<bool> AreCreateFormControlsVisibleAsync()
    {
        return await MerchantSearchInput.IsVisibleAsync() &&
               await AmountInput.IsVisibleAsync() &&
               await DateOfExpenseInput.IsVisibleAsync() &&
               await MedicalCategory.IsVisibleAsync() &&
               await CancelButton.IsVisibleAsync() &&
               await SaveExpenseButton.IsVisibleAsync();
    }

    public async Task<bool> AreEditOrReviewControlsVisibleAsync()
    {
        return await AmountInput.IsVisibleAsync() &&
               await CancelButton.IsVisibleAsync();
    }

    public async Task FillExpenseFormAsync(ExpenseFormData data)
    {
        await AmountInput.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10000
        });

        if (!string.IsNullOrWhiteSpace(data.Merchant))
        {
            await FillMerchantAsync(data.Merchant);
        }

        if (!string.IsNullOrWhiteSpace(data.Amount))
        {
            await AmountInput.FillAsync(data.Amount);
        }

        if (!string.IsNullOrWhiteSpace(data.DateOfExpense))
        {
            await DateOfExpenseInput.FillAsync(data.DateOfExpense);
        }

        if (!string.IsNullOrWhiteSpace(data.Comment))
        {
            await CommentTextArea.FillAsync(data.Comment);
        }

        await SelectCategoryAsync(data.Category);

        if (!string.IsNullOrWhiteSpace(data.ExpenseType))
        {
            await SelectExpenseTypeAsync(data.ExpenseType);
        }

        if (data.PaySomeoneElse)
        {
            await PaySomeoneElseRadio.CheckAsync();
        }
        else
        {
            await ReimburseSelfRadio.CheckAsync();
        }
    }

    public async Task FillMerchantAsync(string merchant)
    {
        await MerchantSearchInput.FillAsync(merchant);
        await Task.Delay(500);

        var suggestion = MerchantTypeaheadSuggestions.First;
        if (await suggestion.IsVisibleAsync())
        {
            await suggestion.ClickAsync();
            return;
        }

        await DismissOverlaysAsync();
    }

    public async Task DismissOverlaysAsync()
    {
        await Page.Keyboard.PressAsync("Escape");
        await Task.Delay(150);

        if (await ModalTitle.IsVisibleAsync())
        {
            await ModalTitle.ClickAsync(new LocatorClickOptions { Force = true });
        }
    }

    public async Task SelectCategoryAsync(string category)
    {
        var locator = category.ToLowerInvariant() switch
        {
            "dental" => DentalCategory,
            "vision" => VisionCategory,
            "pharmacy" => PharmacyCategory,
            _ => MedicalCategory
        };

        await locator.ClickAsync();
    }

    public async Task SelectExpenseTypeAsync(string expenseType)
    {
        await ExpenseTypeDropdown.ClickAsync();
        await Modal.GetByRole(AriaRole.Menuitem, new LocatorGetByRoleOptions { Name = expenseType }).ClickAsync();
        await DismissOverlaysAsync();
    }

    public async Task SelectRecipientAsync(string recipientName)
    {
        await RecipientDropdownToggle.First.ClickAsync();
        await Modal.GetByRole(AriaRole.Menuitem, new LocatorGetByRoleOptions { Name = recipientName }).ClickAsync();
    }

    public async Task SubmitFormAsync()
    {
        await SaveExpenseButton.ScrollIntoViewIfNeededAsync();
        await SaveExpenseButton.ClickAsync();
    }

    public async Task SetAmountAsync(string amount)
    {
        await AmountInput.ClickAsync();
        await AmountInput.ClearAsync();
        await AmountInput.FillAsync(amount);
    }

    public async Task ExpectValidationMessageAsync(string expectedMessage) =>
        await Assertions.Expect(Modal.GetByText(expectedMessage)).ToBeVisibleAsync();

    public async Task ExpectValidationMessageContainingAsync(string textFragment) =>
        await Assertions.Expect(Modal.GetByText(textFragment, new LocatorGetByTextOptions { Exact = false })).ToBeVisibleAsync();

    public async Task ExpectSaveBlockedAsync(string? expectedMessage = null, bool partialMatch = false)
    {
        await Assertions.Expect(Modal).ToBeVisibleAsync();

        if (!string.IsNullOrWhiteSpace(expectedMessage))
        {
            if (partialMatch)
            {
                await ExpectValidationMessageContainingAsync(expectedMessage);
            }
            else
            {
                await ExpectValidationMessageAsync(expectedMessage);
            }

            return;
        }

        await Assertions.Expect(ValidationErrors.First).ToBeVisibleAsync();
    }
}
