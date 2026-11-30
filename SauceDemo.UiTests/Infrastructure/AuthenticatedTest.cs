using SauceDemo.UiTests.Configuration;

namespace SauceDemo.UiTests.Infrastructure
{
    public class AuthenticatedTest : BaseTest
    {
        [SetUp]
        public async Task LoginBeforeEachTest()
        {
            await LoginPage.LoginAsync(TestSettings.ValidUsername, TestSettings.ValidPassword);

            await ProductsPage.WaitUntilLoadedAsync();
        }
    }
}