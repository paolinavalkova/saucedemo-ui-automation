using SauceDemo.UiTests.Configuration;
using Microsoft.Playwright;

namespace SauceDemo.UiTests.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;
        private readonly ILocator _usernameInput;
        private readonly ILocator _passwordInput;
        private readonly ILocator _loginButton;
        public ILocator ErrorMessage { get; }

        public LoginPage(IPage page)
        {
            _page = page;
            _usernameInput = _page.GetByTestId("username");
            _passwordInput = _page.GetByTestId("password");
            _loginButton = _page.GetByRole(AriaRole.Button, new() { Name = "Login" });
            ErrorMessage = _page.GetByRole(AriaRole.Alert);
        }

        public async Task LoginAsync(string username, string password)
        {
            await _usernameInput.FillAsync(username);
            await _passwordInput.FillAsync(password);
            await _loginButton.ClickAsync();
        }
    }
}