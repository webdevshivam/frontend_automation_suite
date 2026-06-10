using Microsoft.Playwright;
using UITestAutomation.Core.Base;
using UITestAutomation.Locators;
using UITestAutomation.Models;

namespace UITestAutomation.PageObjects.Components;

public sealed class ExpenseCardListComponent : BasePage
{
    public ExpenseCardListComponent(IPage page) : base(page) { }

    public ILocator ExpenseCards => Page.Locator(ManageExpensesLocators.ExpenseCardItem);

    public async Task<int> GetCardCountAsync() => await ExpenseCards.CountAsync();

    public async Task<IReadOnlyList<ExpenseCardData>> GetAllCardsAsync()
    {
        var count = await GetCardCountAsync();
        var cards = new List<ExpenseCardData>();

        for (var i = 0; i < count; i++)
        {
            cards.Add(await GetCardAtIndexAsync(i));
        }

        return cards;
    }

    public async Task<ExpenseCardData> GetCardAtIndexAsync(int index)
    {
        var card = ExpenseCards.Nth(index);
        var amount = await card.Locator(".amount").InnerTextAsync();
        var date = await card.Locator(".col-12.align-content-center.col-sm-6.col-md-6.col-lg-6 .row").First.InnerTextAsync();
        var merchant = await card.Locator(".expense-card-currency.expense-font-size-class.align-content-center").InnerTextAsync();
        var plan = await card.Locator(".mx-2.my-2").InnerTextAsync();
        var status = await card.Locator(".pill .small").InnerTextAsync();
        var sourceIcon = card.Locator("svg[data-icon='receipt'], svg[data-icon='credit-card']").First;
        var sourceType = await sourceIcon.GetAttributeAsync("data-icon") ?? string.Empty;

        return new ExpenseCardData
        {
            Amount = amount.Trim(),
            Date = date.Trim(),
            Merchant = merchant.Trim(),
            Plan = plan.Trim(),
            Status = status.Trim(),
            SourceType = sourceType
        };
    }

    public async Task OpenCardAtIndexAsync(int index)
    {
        var card = ExpenseCards.Nth(index);
        await card.ScrollIntoViewIfNeededAsync();
        await card.ClickAsync(new LocatorClickOptions { Force = true });
    }

    public async Task OpenFirstExpenseFromTableAsync() => await OpenCardAtIndexAsync(0);

    public async Task<int?> FindFirstCardIndexByStatusAsync(Func<string, bool> statusMatcher)
    {
        var count = await GetCardCountAsync();
        for (var i = 0; i < count; i++)
        {
            var status = (await ExpenseCards.Nth(i).Locator(".pill .small").InnerTextAsync()).Trim();
            if (statusMatcher(status))
            {
                return i;
            }
        }

        return null;
    }

    public async Task<int?> FindSubmittedExpenseIndexAsync()
    {
        return await FindFirstCardIndexByStatusAsync(status =>
            status.Contains("submit", StringComparison.OrdinalIgnoreCase) ||
            status.Contains("pending", StringComparison.OrdinalIgnoreCase) ||
            status.Contains("review", StringComparison.OrdinalIgnoreCase));
    }

    public async Task<bool> AllCardsHaveRequiredFieldsAsync()
    {
        var cards = await GetAllCardsAsync();
        return cards.All(c =>
            !string.IsNullOrWhiteSpace(c.Amount) &&
            !string.IsNullOrWhiteSpace(c.Date) &&
            !string.IsNullOrWhiteSpace(c.Merchant) &&
            !string.IsNullOrWhiteSpace(c.Plan) &&
            !string.IsNullOrWhiteSpace(c.Status));
    }
}
