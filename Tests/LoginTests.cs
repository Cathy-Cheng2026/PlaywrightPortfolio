using System.Text.RegularExpressions;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using PlaywrightPortfolio.Pages;

namespace PlaywrightPortfolio.Tests;

[Parallelizable(ParallelScope.Self)]
[TestFixture]
public class LoginTests : PageTest
{
    private LoginPages _loginPage = null!;

    [SetUp]
    public async Task SetUpLoginPage()
    {
        _loginPage = new LoginPages(Page);
        await _loginPage.GotoAsync();
    }

    [Test]
    public async Task ValidUser_ShouldLoginSuccessfully()
    {
      
        await _loginPage.LoginAsync("standard_user", "secret_sauce");

        await Expect(Page).ToHaveURLAsync(new Regex("inventory.html"));

    }

    [TestCase("locked_out_user", "secret_sauce", "locked out")]
    [TestCase("standard_user", "wrong_password", "do not match")]
    [TestCase("", "secret_sauce", "Username is required")]
    [TestCase("standard_user", "", "Password is required")]
    public async Task InvalidLogin_ShouldShowExpectedError(string username, string password, string expectedError)
    {
        await _loginPage.LoginAsync(username, password);

        await Expect(_loginPage.ErrorMessage).ToBeVisibleAsync();
        await Expect(_loginPage.ErrorMessage).ToContainTextAsync(expectedError);
    }
}
