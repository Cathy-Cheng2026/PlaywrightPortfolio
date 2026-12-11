using Microsoft.Playwright;

namespace PlaywrightPortfolio.Pages;

public class CheckoutPage
{
    private readonly IPage _page;

    // Locators
    private ILocator CheckoutButton => _page.Locator("[data-test='checkout']");
    private ILocator FirstNameInput => _page.Locator("[data-test='firstName']");
    private ILocator LastNameInput => _page.Locator("[data-test='lastName']");
    private ILocator PostalCodeInput => _page.Locator("[data-test='postalCode']");
    private ILocator ContinueButton => _page.Locator("[data-test='continue']");
    private ILocator FinishButton => _page.Locator("[data-test='finish']");
    public ILocator CompleteHeader => _page.Locator("[data-test='complete-header']");

    public CheckoutPage(IPage page)
    {
        _page = page;
    }

    public async Task ClickCheckoutAsync()
    {
        await CheckoutButton.ClickAsync();
    }

    public async Task FillShippingInfoAsync(string firstName, string lastName, string postalCode)
    {
        await FirstNameInput.FillAsync(firstName);
        await LastNameInput.FillAsync(lastName);
        await PostalCodeInput.FillAsync(postalCode);
        await ContinueButton.ClickAsync();
    }

    public async Task FinishOrderAsync()
    {
        await FinishButton.ClickAsync();
    }
}