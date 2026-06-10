using Microsoft.Playwright;
using UITestAutomation.Core.Base;
using UITestAutomation.Locators;

namespace UITestAutomation.PageObjects.ExpenseManagement;

public sealed class UploadReceiptModalPage : BasePage
{
    public UploadReceiptModalPage(IPage page) : base(page) { }

    public ILocator Modal => Page.Locator($"#{ManageExpensesLocators.UploadReceiptModalId}");
    public ILocator ModalTitle => Modal.GetByRole(AriaRole.Heading, new LocatorGetByRoleOptions { Name = ManageExpensesLocators.Text.UploadedReceiptsModalTitle });
    public ILocator CloseHeaderButton => Modal.Locator("button.close[aria-label='Close']");
    public ILocator FileInput => Modal.Locator($"#{ManageExpensesLocators.FileInputId}");
    public ILocator DropZoneText => Modal.GetByText("Drop your files here or");
    public ILocator CloseFooterButton => Modal.Locator("button.expense-form-btn").Filter(new LocatorFilterOptions
    {
        HasText = ManageExpensesLocators.Text.CloseButton
    });
    public ILocator CreateExpenseButton => Modal.GetByRole(AriaRole.Button, new LocatorGetByRoleOptions { Name = ManageExpensesLocators.Text.CreateExpenseFromReceiptsButton });

    public async Task WaitForOpenAsync() =>
        await Modal.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });

    public async Task<bool> IsOpenAsync() => await Modal.IsVisibleAsync();

    public async Task UploadFileAsync(string filePath) =>
        await FileInput.SetInputFilesAsync(filePath);

    public async Task CloseAsync()
    {
        if (!await IsOpenAsync())
        {
            return;
        }

        if (await CloseFooterButton.IsVisibleAsync())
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
}
