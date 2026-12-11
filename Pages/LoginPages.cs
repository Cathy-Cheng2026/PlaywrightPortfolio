using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Playwright;

namespace PlaywrightPortfolio.Pages
{
    public class LoginPages
    {
        private readonly IPage _page;

        //Locators
        private ILocator UsernameInput => _page.Locator("[data-test='username']");
        private ILocator PasswordInput => _page.Locator("[data-test='password']");
        private ILocator LoginButton => _page.Locator("[data-test='login-button']");
        public ILocator ErrorMessage => _page.Locator("[data-test='error']");

        public LoginPages(IPage page)
        {
            _page = page;
        }

        public async Task GotoAsync()
        {
            await _page.GotoAsync("https://saucedemo.com");
        }

        public async Task LoginAsync(string username, string password)
        {
            await UsernameInput.FillAsync(username);
            await PasswordInput.FillAsync(password);
            await LoginButton.ClickAsync();
        }
    }
}
