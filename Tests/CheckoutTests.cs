using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using PlaywrightPortfolio.Pages;

namespace PlaywrightPortfolio.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class CheckoutTests : PageTest
{
     private LoginPages _loginPage = null!;
    private InventoryPage _inventoryPage = null!;
    private CheckoutPage _checkoutPage = null!;

    [SetUp]
    public async Task SetUpAuthenticatedUser()
    {
        _loginPage = new LoginPages(Page);
        _inventoryPage = new InventoryPage(Page);
        _checkoutPage = new CheckoutPage(Page);

        await _loginPage.GotoAsync();
        await _loginPage.LoginAsync("standard_user", "secret_sauce");
        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("inventory.html"));
    }

    [Test]
    public async Task AddItemToCart_ShouldUpdateCartBadgeCount()
    {
  
        await _inventoryPage.AddBackpackToCartAsync();
        await Expect(_inventoryPage.CartBadge).ToHaveTextAsync("1");

        await _inventoryPage.GoToCartAsync();
        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("cart.html"));
        await Expect(Page.Locator(".cart_item .inventory_item_name")).ToHaveTextAsync("Sauce Labs Backpack");

    }

    [Test]
    public async Task CompleteCheckout_ShouldShowOrderConfirmation()
    {

        await _inventoryPage.AddBackpackToCartAsync();
        await _inventoryPage.GoToCartAsync();

        await _checkoutPage.ClickCheckoutAsync();
        await _checkoutPage.FillShippingInfoAsync("Alex", "Tremblay", "J7C 1A1");
        await _checkoutPage.FinishOrderAsync();

        await Expect(_checkoutPage.CompleteHeader).ToHaveTextAsync("Thank you for your order!");

    }
}