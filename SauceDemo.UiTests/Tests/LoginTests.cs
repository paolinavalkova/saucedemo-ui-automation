using SauceDemo.UiTests.Configuration;
using SauceDemo.UiTests.Infrastructure;
using SauceDemo.UiTests.Pages;

namespace SauceDemo.UiTests.Tests
{
    public class LoginTests : BaseTest
    {
        [Test]
        public async Task Login_WithValidCredentials_ShouldOpenInventory()
        {
            await LoginPage.LoginAsync(TestSettings.ValidUsername, TestSettings.ValidPassword);

            await Expect(Page).ToHaveURLAsync(TestSettings.BaseUrl + TestSettings.InventoryPath);

            await Expect(ProductsPage.Title).ToBeVisibleAsync();

            await Expect(Page.Locator(".inventory_list")).ToBeVisibleAsync();
        }

        [Test]
        public async Task Login_WithInvalidCredentials_ShouldShowError()
        {
            await LoginPage.LoginAsync(TestSettings.InvalidUsername, TestSettings.ValidPassword);

            await Expect(Page).ToHaveURLAsync(TestSettings.BaseUrl);

            await Expect(LoginPage.ErrorMessage).ToContainTextAsync(TestSettings.ErrorMessage);
        }
    }
}
