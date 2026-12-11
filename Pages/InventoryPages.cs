using Microsoft.Playwright;

namespace PlaywrightPortfolio.Pages;

public class InventoryPage
{
    private readonly IPage _page;

    private ILocator BackpackAddButton => _page.Locator("[data-test='add-to-cart-sauce-labs-backpack']");
    private ILocator CartLink => _page.Locator("[data-test='shopping-cart-link']");
    public ILocator CartBadge => _page.Locator("[data-test='shopping-cart-badge']");

    public InventoryPage(IPage page)
    {
        _page = page;
    }

    public async Task AddBackpackToCartAsync()
    {
        await BackpackAddButton.ClickAsync();
    }

    public async Task GoToCartAsync()
    {
        await CartLink.ClickAsync();
    }
}